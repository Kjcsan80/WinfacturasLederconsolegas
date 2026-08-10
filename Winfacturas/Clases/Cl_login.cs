using MySqlX.XDevAPI;
using Newtonsoft;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using Winfacturas.Clases;

namespace Winfacturas
{
    public class cl_login
    {
        private string _user = ConfigurationManager.AppSettings["User"];
        private string _password = ConfigurationManager.AppSettings["Password"];
        private string _url = ConfigurationManager.AppSettings["Servidor"];
        private string _bases = ConfigurationManager.AppSettings["Bases"];
        private string _sesiones = "";

        public string user { get => _user; set => _user = value; }
        public string password { get => _password; set => _password = value; }
        public string url { get => _url; set => _url = value; }
        public string bases { get => _bases; set => _bases = value; }
        public string sesiones { get => _sesiones; set => _sesiones = value; }
        

        public string Cl_login(Login_ usuariologin)
        {
            string urls = usuariologin.url + "/b1s/v1/Login";
            LoginRequests loginRequest = new LoginRequests()
            {
                UserName = usuariologin.user,
                Password = usuariologin.password,
                CompanyDB = usuariologin.bases
            };

            string jsonRequestBody = JsonConvert.SerializeObject(loginRequest);
            // Make the request
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(urls);
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = "POST";
            httpWebRequest.KeepAlive = true;
            httpWebRequest.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
            httpWebRequest.ServicePoint.Expect100Continue = false;
            using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
            {
                streamWriter.Write(jsonRequestBody);
            }


            try
            {
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    var result = streamReader.ReadToEnd();
                    var responseInstance = JsonConvert.DeserializeObject<LoginResponse>(result);

                    // Console.WriteLine("Logged in successfully.");
                    return responseInstance.SessionId;


                }

            }
            catch (Exception ex)
            { return null; }



        }

        public async Task<string> BusinessInvoiceBatch(Login_ cl, JArray invoices, string sessionId)
        {
            //string postingUrl = $"{cl.url}/b1s/v1/$batch";
            // string boundary = "batch_" + Guid.NewGuid().ToString("N");
            //string postingUrl = "https://192.168.11.254:50000/b1s/v1/$batch";
           
            string postingUrl = ConfigurationManager.AppSettings["Urlbatch"]; 
            string boundary = "batch_" + Guid.NewGuid().ToString("N");

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(postingUrl);
            request.Method = "POST";
            request.KeepAlive = true;
            request.ContentType = $"multipart/mixed; boundary={boundary}";
            request.Accept = "application/json";
            request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
            request.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
            request.ServicePoint.Expect100Continue = false;

            var sb = new StringBuilder();

            foreach (JObject invoice in invoices)
            {
                sb.AppendLine($"--{boundary}");
                sb.AppendLine("Content-Type: application/http");
                sb.AppendLine("Content-Transfer-Encoding: binary");
                sb.AppendLine();
                sb.AppendLine("POST Invoices HTTP/1.1");
                sb.AppendLine("Content-Type: application/json");
                sb.AppendLine();
                sb.AppendLine(invoice.ToString(Newtonsoft.Json.Formatting.None));
                sb.AppendLine();
            }

            sb.AppendLine($"--{boundary}--");

            using (var streamWriter = new StreamWriter(request.GetRequestStream()))
            {
                await streamWriter.WriteAsync(sb.ToString());
            }

            using (HttpWebResponse response = (HttpWebResponse)await request.GetResponseAsync())
            {
                string result;
                using (var streamReader = new StreamReader(response.GetResponseStream()))
                {
                    result = await streamReader.ReadToEndAsync();
                }

                if (response.StatusCode == HttpStatusCode.Accepted || response.StatusCode == HttpStatusCode.OK)
                {
                   
                    return result ;
                }
                else
                {
                    await GmailHelper.SendBatchResponseViaGmailAsync(result + sb.ToString());
                    return result;
                    throw new Exception($"Error en batch: {response.StatusCode}, {result}");
                }
            }
        }

      

        public async Task<string> BusinessInvoiceWithPaymentsByType_(
    Login_ cl,
    JArray facturas,
    string sessionId,
    List<PaymentConfig> paymentConfigs)
        {
            //string postingUrl = "https://192.168.11.254:50000/b1s/v1/$batch";
            string postingUrl = ConfigurationManager.AppSettings["Urlbatch"];


            string boundary = "batch_" + Guid.NewGuid().ToString("N");

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(postingUrl);
            request.Method = "POST";
            request.KeepAlive = true;
            request.ContentType = $"multipart/mixed; boundary={boundary}";
            request.Accept = "application/json";
            request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
            request.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
            request.ServicePoint.Expect100Continue = false;

            var sb = new StringBuilder();
            int refIndex = 1;

            foreach (JObject invoice in facturas)
            {
                // 🔹 Agregar factura
                sb.AppendLine($"--{boundary}");
                sb.AppendLine("Content-Type: application/http");
                sb.AppendLine("Content-Transfer-Encoding: binary");
                sb.AppendLine($"Content-ID: {refIndex}");
                sb.AppendLine();
                sb.AppendLine("POST Invoices HTTP/1.1");
                sb.AppendLine("Content-Type: application/json");
                sb.AppendLine();
                sb.AppendLine(invoice.ToString(Newtonsoft.Json.Formatting.None));
                sb.AppendLine();

                decimal docTotal = invoice["DocTotal"]?.Value<decimal>() ?? 0;
                string paymentType = invoice["PaymentType"]?.Value<string>() ?? "Efectivo";

                // 🔹 Buscar configuración
                PaymentConfig config = paymentConfigs
                    .FirstOrDefault(c => c.TipoPago.Equals(paymentType, StringComparison.OrdinalIgnoreCase))
                    ?? paymentConfigs.First(c => c.TipoPago == "Efectivo");

                // 🔹 Crear pago
                JObject payment = new JObject
                {
                    ["CardCode"] = invoice["CardCode"],
                    ["DocDate"] = DateTime.Parse(invoice["DocDate"]?.ToString() ?? DateTime.Now.ToString()).ToString("yyyy-MM-dd"),
                    ["Series"] = config.Series,
                    ["Invoices"] = new JArray
            {
                new JObject
                {
                    ["DocEntry"] = $"${refIndex}.DocEntry",
                    ["SumApplied"] = docTotal
                }
            }
                };

                if (paymentType.Equals("TarjetaCredito", StringComparison.OrdinalIgnoreCase))
                {
                    //  Pago con tarjeta de crédito
                    var creditCards = new JArray
            {
                new JObject
                {
                    ["CreditCard"] = config.CreditCardId,
                    ["CreditAcct"] = config.CuentaContable,
                    ["CreditCardNumber"] = invoice["NumAtCard"]?.ToString(),
                    ["CardValidUntil"] = DateTime.Now.AddYears(2).ToString("yyyy-MM-dd"),
                    ["VoucherNum"] = invoice["NumAtCard"]?.ToString(),
                    ["CreditSum"] = docTotal,
                    ["U_TipoCompSRI"] = "18",
                    ["U_CxsNumVoucher"] = invoice["NumAtCard"]?.ToString(),
                    ["U_CxsAutVoucher"] = invoice["U_NUM_AUTOR"]?.ToString(),
                    ["U_CxsNumLote"] = "L" + invoice["NumAtCard"]?.ToString()
                }
            };
                    payment["PaymentCreditCards"] = creditCards;
                }
                else
                {
                    // 👉 Efectivo, Transferencia o Cheque
                    payment["CashAccount"] = config.CuentaContable;
                    payment["CashSum"] = docTotal;
                }

                // 🔹 Agregar pago al batch
                sb.AppendLine($"--{boundary}");
                sb.AppendLine("Content-Type: application/http");
                sb.AppendLine("Content-Transfer-Encoding: binary");
                sb.AppendLine();
                sb.AppendLine("POST IncomingPayments HTTP/1.1");
                sb.AppendLine("Content-Type: application/json");
                sb.AppendLine();
                sb.AppendLine(payment.ToString(Newtonsoft.Json.Formatting.None));
                sb.AppendLine();

                refIndex += 2;
            }

            sb.AppendLine($"--{boundary}--");

            // 🔹 Enviar a SAP
            using (var streamWriter = new StreamWriter(request.GetRequestStream()))
            {
                await streamWriter.WriteAsync(sb.ToString());
            }

            using (HttpWebResponse response = (HttpWebResponse)await request.GetResponseAsync())
            {
                var streamReader = new StreamReader(response.GetResponseStream());
                return await streamReader.ReadToEndAsync();
            }
        }





        public async Task<string> BusinessInvoiceWithPaymentsByType(
    Login_ cl,
    JArray facturas,
    string sessionId,
    List<PaymentConfig> paymentConfigs)
        {
            //string postingUrl = "https://192.168.11.254:50000/b1s/v1/$batch";
            string postingUrl = ConfigurationManager.AppSettings["Urlbatch"];

            string boundary = "batch_" + Guid.NewGuid().ToString("N");

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(postingUrl);
            request.Method = "POST";
            request.KeepAlive = true;
            request.ContentType = $"multipart/mixed; boundary={boundary}";
            request.Accept = "application/json";
            request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
            request.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
            request.ServicePoint.Expect100Continue = false;

            var sb = new StringBuilder();
            int contentId = 1;

            foreach (JObject invoice in facturas)
            {
                // 🔹 Agregar factura al batch
                sb.AppendLine($"--{boundary}");
                sb.AppendLine("Content-Type: application/http");
                sb.AppendLine("Content-Transfer-Encoding: binary");
                sb.AppendLine($"Content-ID: {contentId}");
                sb.AppendLine();
                sb.AppendLine("POST Invoices HTTP/1.1");
                sb.AppendLine("Content-Type: application/json");
                sb.AppendLine();
                sb.AppendLine(invoice.ToString(Newtonsoft.Json.Formatting.None));
                sb.AppendLine();

                decimal docTotal = invoice["DocTotal"]?.Value<decimal>() ?? 0;
                string paymentType = invoice["PaymentType"]?.Value<string>() ?? "Efectivo";

                // 🔹 Buscar configuración de pago
                PaymentConfig config = paymentConfigs
                    .FirstOrDefault(c => c.TipoPago.Equals(paymentType, StringComparison.OrdinalIgnoreCase))
                    ?? paymentConfigs.First(c => c.TipoPago == "Efectivo");

                // 🔹 Crear pago
                JObject payment = new JObject
                {
                    ["CardCode"] = invoice["CardCode"],
                    ["DocDate"] = DateTime.Parse(invoice["DocDate"]?.ToString() ?? DateTime.Now.ToString())
                                    .ToString("yyyy-MM-dd"),
                    ["Series"] = config.Series,
                    ["Invoices"] = new JArray
            {
                new JObject
                {
                    ["DocEntry"] = $"${contentId}.DocEntry",
                    ["SumApplied"] = docTotal
                }
            }
                };

                if (paymentType.Equals("TarjetaCredito", StringComparison.OrdinalIgnoreCase))
                {
                    // 👉 Pago con tarjeta de crédito
                    var creditCards = new JArray
            {
                new JObject
                {
                    ["CreditCard"] = config.CreditCardId,
                    ["CreditAcct"] = config.CuentaContable,
                    ["CreditCardNumber"] = invoice["NumAtCard"]?.ToString(),
                    ["CardValidUntil"] = DateTime.Now.AddYears(2).ToString("yyyy-MM-dd"),
                    ["VoucherNum"] = invoice["NumAtCard"]?.ToString(),
                    ["CreditSum"] = docTotal,
                    ["U_TipoCompSRI"] = "18",
                    ["U_CxsNumVoucher"] = invoice["NumAtCard"]?.ToString(),
                    ["U_CxsAutVoucher"] = invoice["U_NUM_AUTOR"]?.ToString(),
                    ["U_CxsNumLote"] = "L" + invoice["NumAtCard"]?.ToString()
                }
            };
                    payment["PaymentCreditCards"] = creditCards;
                }
                else
                {
                    // 👉 Efectivo o transferencia
                    payment["CashAccount"] = config.CuentaContable;
                    payment["CashSum"] = docTotal;
                }

                // 🔹 Agregar pago al batch
                sb.AppendLine($"--{boundary}");
                sb.AppendLine("Content-Type: application/http");
                sb.AppendLine("Content-Transfer-Encoding: binary");
                sb.AppendLine();
                sb.AppendLine("POST IncomingPayments HTTP/1.1");
                sb.AppendLine("Content-Type: application/json");
                sb.AppendLine();
                sb.AppendLine(payment.ToString(Newtonsoft.Json.Formatting.None));
                sb.AppendLine();

                contentId++; // Incrementar para la siguiente factura
            }

            sb.AppendLine($"--{boundary}--");

            // 🔹 Enviar batch a SAP
            using (var streamWriter = new StreamWriter(request.GetRequestStream()))
            {
                await streamWriter.WriteAsync(sb.ToString());
            }

            using (HttpWebResponse response = (HttpWebResponse)await request.GetResponseAsync())
            {
                using (var streamReader = new StreamReader(response.GetResponseStream()))
                {
                    return await streamReader.ReadToEndAsync();
                }
            }
        }


        public async Task<string> BusinessInvoiceWithPaymentsBatchOptimized(
    Login_ cl,
    JArray facturas,
    string sessionId,
    List<PaymentConfig> paymentConfigs)
        {
            //   string postingUrl = "https://192.168.11.254:50000/b1s/v1/$batch";
            string postingUrl = ConfigurationManager.AppSettings["Urlbatch"];
            string batchBoundary = "batch_" + Guid.NewGuid().ToString("N");
            string changesetBoundary = "changeset_" + Guid.NewGuid().ToString("N");

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(postingUrl);
            request.Method = "POST";
            request.KeepAlive = true;
            request.ContentType = $"multipart/mixed; boundary={batchBoundary}";
            request.Accept = "application/json";
            request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
            request.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
            request.ServicePoint.Expect100Continue = false;

            var sb = new StringBuilder();

            // 🔹 Abrir batch
            sb.AppendLine($"--{batchBoundary}");
            sb.AppendLine($"Content-Type: multipart/mixed; boundary={changesetBoundary}");
            sb.AppendLine();

            int contentId = 1;

            foreach (JObject invoice in facturas)
            {
                decimal docTotal = invoice["DocTotal"]?.Value<decimal>() ?? 0;
                string paymentType = invoice["PaymentType"]?.Value<string>() ?? "Efectivo";

                // 🔹 Configuración de pago
                PaymentConfig config = paymentConfigs
                    .FirstOrDefault(c => c.TipoPago.Equals(paymentType, StringComparison.OrdinalIgnoreCase))
                    ?? paymentConfigs.First(c => c.TipoPago == "Efectivo");

                // =========================
                // 🔹 FACTURA
                // =========================
                sb.AppendLine($"--{changesetBoundary}");
                sb.AppendLine("Content-Type: application/http");
                sb.AppendLine("Content-Transfer-Encoding: binary");
                sb.AppendLine($"Content-ID: {contentId}");
                sb.AppendLine();
                sb.AppendLine("POST Invoices HTTP/1.1");
                sb.AppendLine("Content-Type: application/json");
                sb.AppendLine();
                sb.AppendLine(invoice.ToString(Newtonsoft.Json.Formatting.None));
                sb.AppendLine();

                // =========================
                // 🔹 PAGO
                // =========================
                JObject payment = new JObject
                {
                    ["CardCode"] = invoice["CardCode"],
                    ["DocDate"] = DateTime.Parse(invoice["DocDate"]?.ToString() ?? DateTime.Now.ToString())
                                    .ToString("yyyy-MM-dd"),
                    ["Series"] = config.Series,
                    ["Invoices"] = new JArray
            {
                new JObject
                {
                    ["DocEntry"] = $"$${contentId}.DocEntry",
                    ["SumApplied"] = docTotal
                }
            }
                };

                if (paymentType.Equals("TarjetaCredito", StringComparison.OrdinalIgnoreCase))
                {
                    var creditCards = new JArray
            {
                new JObject
                {
                    ["CreditCard"] = config.CreditCardId,
                    ["CreditAcct"] = config.CuentaContable,
                    ["CreditCardNumber"] = invoice["NumAtCard"]?.ToString(),
                    ["CardValidUntil"] = DateTime.Now.AddYears(2).ToString("yyyy-MM-dd"),
                    ["VoucherNum"] = invoice["NumAtCard"]?.ToString(),
                    ["CreditSum"] = docTotal,
                    ["U_TipoCompSRI"] = "18",
                    ["U_CxsNumVoucher"] = invoice["NumAtCard"]?.ToString(),
                    ["U_CxsAutVoucher"] = invoice["U_NUM_AUTOR"]?.ToString(),
                    ["U_CxsNumLote"] = "L" + invoice["NumAtCard"]?.ToString()
                }
            };
                    payment["PaymentCreditCards"] = creditCards;
                }
                else
                {
                    payment["CashAccount"] = config.CuentaContable;
                    payment["CashSum"] = docTotal;
                }

                sb.AppendLine($"--{changesetBoundary}");
                sb.AppendLine("Content-Type: application/http");
                sb.AppendLine("Content-Transfer-Encoding: binary");
                sb.AppendLine();
                sb.AppendLine("POST IncomingPayments HTTP/1.1");
                sb.AppendLine("Content-Type: application/json");
                sb.AppendLine();
                sb.AppendLine(payment.ToString(Newtonsoft.Json.Formatting.None));
                sb.AppendLine();

                contentId++;
            }

            // 🔹 Cerrar changeset y batch
            sb.AppendLine($"--{changesetBoundary}--");
            sb.AppendLine($"--{batchBoundary}--");

            // 🔹 Enviar batch a SAP
            using (var streamWriter = new StreamWriter(request.GetRequestStream()))
            {
                await streamWriter.WriteAsync(sb.ToString());
            }

            using (HttpWebResponse response = (HttpWebResponse)await request.GetResponseAsync())
            {
                using (var streamReader = new StreamReader(response.GetResponseStream()))
                {
                    return await streamReader.ReadToEndAsync();
                }
            }
        }



        public void cl_logout(Login_ cl, string sessionId)
        {
            string logoutUrl = cl.url + "/b1s/v1/Logout";

            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(logoutUrl);
                request.Method = "POST";
                request.KeepAlive = true;
                request.Accept = "application/json";
                request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
                request.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
                request.ServicePoint.Expect100Continue = false;
                //httpWebRequest.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
                //httpWebRequest.ServicePoint.Expect100Continue = false;



                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    if (response.StatusCode == HttpStatusCode.NoContent
                        || response.StatusCode == HttpStatusCode.OK)
                    {
                        Console.WriteLine("Logged out successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Logout failed. Status code: " + response.StatusCode);
                    }
                }
            }
            catch (Exception ex)
            {
                // Console.WriteLine("An error occurred during logout: " + ex.Message);
            }
        }


        public async Task<string>  GrabarPagoRecibidos(Login_ cl,  Cl_orct cabecera_, List<cl_PaymentInvoices> facturas_, string sessionId)
        {
            string postingUrl = cl.url + "/b1s/v1/IncomingPayments";
            JArray listinvoice = new JArray();
            JArray listcheck = new JArray();

            foreach (var item in facturas_)
            {
                JObject invoice = new JObject
                    {
                                    { "LineNum", 0 },
                                    { "DocEntry", item.DocEntry },
                                 //   {"DocNum", item.DocNum },
                                    {"SumApplied", item.SumApplied },
                                    {"AppliedFC", 0.0},
                                    {"AppliedSys", item.SumApplied},
                                    {"DocRate", 0.0 },
                                    {"DocLine", 0 },
                                    {"InvoiceType","it_Invoice" },
                                    {"DiscountPercent", 0.0 },
                                    {"PaidSum", 0.0 },
                                    {"InstallmentId", 1 },

                    };
                listinvoice.Add(invoice);
            }
            JObject cabecera = new JObject
                {   {"DocType","rCustomer"},
                    {"DocDate",cabecera_.DocDate},
                    {"CardCode", cabecera_.CardCode},
                    {"CashAccount", cabecera_.CashAccount },
                    {"DocCurrency", "USD" },
                    {"CashSum", cabecera_.CashSum },
                  //  {"CheckAccount", null},
                    {"TransferAccount", null },
                    {"TransferSum", 0.0 },
                    {"TransferDate", null },
                    {"TransferReference", null },
                    {"LocalCurrency", "tNO" },
                    {"DocRate", 0.0 },
                    {"Reference1","zencillo" },
                    {"Reference2", null},
                    {"CounterReference", null },
                    {"Remarks", null },
                    {"ApplyVAT", "tNO" },
                    {"TaxDate",cabecera_.TaxDate },
                    {"Series", cabecera_.Series },
              
              //       new JProperty("PaymentInvoices", new JArray())
            
                };
            //cabecera.Add("PaymentChecks", listcheck);
            //if (listinvoice.Count > 0)
            //{
            //    cabecera.Add("PaymentInvoices", listinvoice);
            //}
            cabecera.Add("PaymentInvoices", listinvoice);
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(postingUrl);
                request.Method = "POST";
                request.KeepAlive = true;
                request.ContentType = "application/json";
                request.Accept = "application/json";
                request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
                request.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
                request.ServicePoint.Expect100Continue = false;
                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(cabecera);
                    streamWriter.Flush();
                    streamWriter.Close();
                }
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    var result = "";
                    using (var streamReader = new StreamReader(response.GetResponseStream()))
                    {
                        result = streamReader.ReadToEnd();
                    }

                    if (response.StatusCode == HttpStatusCode.Created)
                    {
                        JObject jsonObject = JObject.Parse(result);

                        // Extract the meaningful values
                        int docEntry = (int)jsonObject["DocEntry"];
                        int docNum = (int)jsonObject["DocNum"];

                        Console.WriteLine(string.Format("Pagos Recibidos added successfully with DocEntry = {0} and DocNum = {1}", docEntry, docNum));
                        return docEntry.ToString();
                    }
                    else
                    {
                        Console.WriteLine("Failed to add Pagos Recibidos. Status code: " + response.StatusCode);
                        return "0";
                    }
                }


            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while adding the Pagos Recibidos: " + ex.Message);
                return "0";

            }

        }

        public async Task<string> GrabarPagoRecibidosCreditCard(Login_ cl,  Cl_orct cabecera_
            , List<cl_PaymentInvoices> facturas_
            , List<CL_PaymentCreditCard> CreditCard_,string sessionId
            )
        {
            string postingUrl = cl.url + "/b1s/v1/IncomingPayments";
            JArray listinvoice = new JArray();
            JArray listcheck = new JArray();
            JArray listCreditcard = new JArray();

            

            foreach (var item in facturas_)
            {
                JObject invoice = new JObject
                    {
                                    { "LineNum", 0 },
                                    { "DocEntry", item.DocEntry },
                                    {"SumApplied", item.SumApplied },
                                    {"AppliedFC", 0.0},
                                    {"AppliedSys", item.SumApplied},
                                    {"DocRate", 0.0 },
                                    {"DocLine", 0 },
                                    {"InvoiceType","it_Invoice" },
                                    {"DiscountPercent", 0.0 },
                                    {"PaidSum", item.SumApplied },
                                    {"InstallmentId", 1 },

                    };
                listinvoice.Add(invoice);
            }



            JObject cabecera = new JObject
                {   {"DocType","rCustomer"},
                    {"DocDate",cabecera_.DocDate},
                    {"CardCode", cabecera_.CardCode},
                    {"CashAccount", cabecera_.CashAccount },
                    {"DocCurrency", "USD" },
                    {"CashSum", cabecera_.CashSum },
                    {"TransferAccount", null },
                    {"TransferSum", 0.0 },
                    {"TransferDate", null },
                    {"TransferReference", null },
                    {"LocalCurrency", "tNO" },
                    {"DocRate", 0.0 },
                    {"Reference1","zencillo" },
                    {"Reference2", null},
                    {"CounterReference", null },
                    {"Remarks", null },
                    {"ApplyVAT", "tNO" },
                    {"TaxDate",cabecera_.TaxDate },
                    {"Series", cabecera_.Series },
   
           
                };

            if (CreditCard_ != null || CreditCard_.Count > 0)
            {
                foreach (var citem in CreditCard_)
                {
                    JObject lCreditcard = new JObject
                {   {"CreditCard" , citem.CreditCard }, // Visa, Mastercard, etc. (según tu configuración SAP)
                    {"CreditAcct" , citem.CreditAcct },
                    {"CreditCardNumber" , citem.CreditCardNumber },
                    {"CardValidUntil" , citem.CardValidUntil },
                    {"VoucherNum" , citem.VoucherNum },
                    {"CreditSum" , citem.CreditSum  },
                
                  
                   
                };
                    listCreditcard.Add(lCreditcard);
                }
                cabecera.Add("PaymentCreditCards", listCreditcard);
            }


            
            cabecera.Add("PaymentInvoices", listinvoice);
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(postingUrl);
                request.Method = "POST";
                request.KeepAlive = true;
                request.ContentType = "application/json";
                request.Accept = "application/json";
                request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
                request.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
                request.ServicePoint.Expect100Continue = false;
                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(cabecera);
                    streamWriter.Flush();
                    streamWriter.Close();
                }
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    var result = "";
                    using (var streamReader = new StreamReader(response.GetResponseStream()))
                    {
                        result = streamReader.ReadToEnd();
                    }

                    if (response.StatusCode == HttpStatusCode.Created)
                    {
                        JObject jsonObject = JObject.Parse(result);

                        // Extract the meaningful values
                        int docEntry = (int)jsonObject["DocEntry"];
                        int docNum = (int)jsonObject["DocNum"];

                       // Console.WriteLine(string.Format("Pagos Recibidos added successfully with DocEntry = {0} and DocNum = {1}", docEntry, docNum));
                        return docEntry.ToString();
                    }
                    else
                    {
                        Console.WriteLine("Failed to add Pagos Recibidos. Status code: " + response.StatusCode);
                        return "0";
                    }
                }


            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while adding the Pagos Recibidos: " + ex.Message);
                return "0";

            }

        }


        public async Task<string> GrabarNotaCreditoAsync(JObject cabecera, string sessionId)
        {
            string postingUrl = "https://192.168.11.254:50000/b1s/v1/CreditNotes";
            
            if (string.IsNullOrEmpty(sessionId))
            {
                Console.WriteLine("X Error: No se pudo iniciar sesión en SAP.");
                return "0";
            } 

            try
            {
                var request = (HttpWebRequest)WebRequest.Create(postingUrl);
                request.Method = "POST";
                request.KeepAlive = true;
                request.ContentType = "application/json";
                request.Accept = "application/json";
                request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                request.ServicePoint.Expect100Continue = false;

                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(cabecera.ToString()); //  Serialización correcta
                    streamWriter.Flush();
                }

                using (var response = (HttpWebResponse)await request.GetResponseAsync())
                using (var streamReader = new StreamReader(response.GetResponseStream()))
                {
                    var result = await streamReader.ReadToEndAsync();

                    if (response.StatusCode == HttpStatusCode.Created)
                    {
                        JObject jsonObject = JObject.Parse(result);

                        int docEntry = (int)jsonObject["DocEntry"];
                        int docNum = (int)jsonObject["DocNum"];

                        Console.WriteLine($" Credit Note added successfully with DocEntry = {docEntry} and DocNum = {docNum}");
                        return docEntry.ToString();
                    }
                    else
                    {
                        Console.WriteLine("X Failed to add Credit Note. Status code: " + response.StatusCode);
                        return "0";
                    }
                }
            }
            catch (WebException ex)
            {
                using (var stream = ex.Response?.GetResponseStream())
                using (var reader = new StreamReader(stream ?? Stream.Null))
                {
                    string errorResponse = reader.ReadToEnd();
                  //  Console.WriteLine("X Error response from SAP: " + errorResponse);
                    await GmailHelper.SendBatchResponseViaGmailAsync(errorResponse);
                }
                
                Console.WriteLine("X Exception: " + ex.Message);
                return "0";
            }
        }

        public async Task<string> GrabarOrdendeVentaSapAsync(JObject cabecera, string sessionId)
        {
            string postingUrl = "https://192.168.11.254:50000/b1s/v1/Orders";

            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(postingUrl);
                request.Method = "POST";
                request.KeepAlive = true;
                request.ContentType = "application/json";
                request.Accept = "application/json";
                request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
                request.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
                request.ServicePoint.Expect100Continue = false;

                using (var streamWriter = new StreamWriter(await request.GetRequestStreamAsync()))
                {
                    await streamWriter.WriteAsync(cabecera.ToString()); 

                }

                using (HttpWebResponse response = (HttpWebResponse)await request.GetResponseAsync())
                {
                    string result;
                    using (var streamReader = new StreamReader(response.GetResponseStream()))
                    {
                        result = await streamReader.ReadToEndAsync();
                    }

                    if (response.StatusCode == HttpStatusCode.Created)
                    {
                        JObject jsonObject = JObject.Parse(result);

                        int docEntry = (int)jsonObject["DocEntry"];
                        int docNum = (int)jsonObject["DocNum"];

                        Console.WriteLine($"✅ Sales Order creada correctamente: DocEntry={docEntry}, DocNum={docNum}");
                        return docEntry.ToString();
                    }
                    else
                    {
                     //   GuardarOrderCSV(cabecera);
                        Console.WriteLine($"❌ Falló la creación de la orden. Código: {response.StatusCode}");
                        return "0";
                    }
                }
            }
            catch (Exception ex)
            {
                await GmailHelper.SendBatchResponseViaGmailAsync(ex.Message);
                return "0";
            }
        }

        private async Task<bool> EsBOMVentaAsync(string itemCode, string sessionId)
        {

            string serviceLayerUrl = "https://192.168.11.254:50000/b1s/v1/";
            string url = $"{serviceLayerUrl}/Items('{itemCode}')";
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.Accept = "application/json";
            request.KeepAlive = true;
            request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
            request.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;

            try
            {
                using (var response = (HttpWebResponse)await request.GetResponseAsync())
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    string json = await reader.ReadToEndAsync();
                    var obj = JObject.Parse(json);

                    // ⚡ Ajusta según tu campo BOM en SAP
                    return obj["ItemType"]?.ToString() == "iSalesBOM";
                }
            }
            catch (WebException ex)
            {
                // Leer mensaje de error de SAP
                if (ex.Response != null)
                {
                    using (var errorResponse = (HttpWebResponse)ex.Response)
                    using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                    {
                        string errorText = await reader.ReadToEndAsync();
                        Console.WriteLine($"Error al consultar ítem: {errorText}");
                    }
                }
                return false;
            }
        }

        public async Task<string> ConsultarPagoAsync(
    Login_ cl,
    int pagoDocEntry,
    string sessionId)
        {
            string url = cl.url + "/b1s/v1/IncomingPayments(" + pagoDocEntry + ")";

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.ContentType = "application/json";
            request.Accept = "application/json";
            request.Headers.Add("Cookie", "B1SESSION=" + sessionId);
            request.ServerCertificateValidationCallback +=
                (a, b, c, d) => true;

            using (HttpWebResponse response =
                   (HttpWebResponse)await request.GetResponseAsync())
            {
                using (StreamReader reader =
                       new StreamReader(response.GetResponseStream()))
                {
                    return await reader.ReadToEndAsync();
                }
            }
        }


        public async Task<string> CancelarPagoRecibidoAsync(
    Login_ cl,
    int docEntry,
    string sessionId)
        {
            string cancelUrl = cl.url + $"/b1s/v1/IncomingPayments({docEntry})/Cancel";

            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(cancelUrl);
                request.Method = "POST";
                request.KeepAlive = true;
                request.ContentType = "application/json";
                request.Accept = "application/json";
                request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
                request.ServerCertificateValidationCallback +=
                    (sender, certificate, chain, sslPolicyErrors) => true;

                request.ServicePoint.Expect100Continue = false;

                // Body vacío requerido por Service Layer
                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write("{}");
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                using (HttpWebResponse response = (HttpWebResponse)await request.GetResponseAsync())
                {
                    string result = "";
                    using (var streamReader = new StreamReader(response.GetResponseStream()))
                    {
                        result = streamReader.ReadToEnd();
                    }

                    if (response.StatusCode == HttpStatusCode.NoContent ||
                        response.StatusCode == HttpStatusCode.OK)
                    {
                        Console.WriteLine($"Pago {docEntry} cancelado correctamente.");
                        return "1";
                    }
                    else
                    {
                        Console.WriteLine("Error al cancelar pago. Status: " + response.StatusCode);
                        return "0";
                    }
                }
            }
            catch (WebException ex)
            {
                using (var errorResponse = (HttpWebResponse)ex.Response)
                using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                {
                    string errorText = reader.ReadToEnd();
                    Console.WriteLine("Error SAP: " + errorText);
                }

                return "0";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error general: " + ex.Message);
                return "0";
            }
        }



    }
}
