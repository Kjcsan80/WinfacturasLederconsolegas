using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Newtonsoft.Json.Linq;
using System.Net;
using System.IO;
using Newtonsoft.Json;
using System.Configuration;
using Winfacturas.Clases;

namespace Winfacturas
{
    public partial class Frm_Facturas : Form
    {

        private string connectionString = ConfigurationManager.AppSettings["connectionStringsql"];
        int paginaActual = 1;
        int tamanioPagina = 30;
        int totalPaginas = 1;


        public Frm_Facturas()
        {
            InitializeComponent();
        }

        private void Frm_Facturas_Load(object sender, EventArgs e)
        {
            //  CargarDatosFactura();
        }




        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        //private void btnBuscar_Click(object sender, EventArgs e)
        //{
        //    BuscarFacturasPorFechas();
        //}


        private void btnBuscar_Click(object sender, EventArgs e)
        {
            LimpiarDataGridView();
            paginaActual = 1;
            CargarFacturas();

        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (paginaActual > 1)
            {
                paginaActual--;
                CargarFacturas();
            }
        }





        private void CargarFacturas()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand("sp_consultar_facturas_paginadas", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@fecha_inicio", dtpInicio.Value.Date);
                    cmd.Parameters.AddWithValue("@fecha_fin", dtpFin.Value.Date);
                    //    cmd.Parameters.AddWithValue("@cliente_nombre", string.IsNullOrWhiteSpace(txtCliente.Text) ? null : txtCliente.Text.Trim());
                    //   cmd.Parameters.AddWithValue("@estado_factura", cmbEstado.SelectedItem.ToString() == "Todos" ? null : cmbEstado.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@pagina", paginaActual);
                    cmd.Parameters.AddWithValue("@tamanio_pagina", tamanioPagina);

                    try
                    {
                        conn.Open();
                        DataTable dt = new DataTable();
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;

                        // Agrega columna con checkbox si no existe
                        if (!dataGridView1.Columns.Contains("Seleccionar"))
                        {
                            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
                            chk.Name = "Seleccionar";
                            chk.HeaderText = "✔";
                            chk.Width = 30;


                            dataGridView1.Columns.Insert(0, chk);

                        }


                        //     SeleccionarCheckBoxEnDataGridView(true); // Para marcar todos

                        // Opcional: obtener total de páginas desde otra consulta
                        if (dt.Rows.Count > 0)
                        {
                            int totalRegistros = Convert.ToInt32(dt.Rows[0]["total_registros"]);
                            totalPaginas = (int)Math.Ceiling(totalRegistros / (double)tamanioPagina);
                        }



                        lblPagina.Text = $"Página {paginaActual} de {totalPaginas}";
                        btnAnterior.Enabled = paginaActual > 1;
                        btnSiguiente.Enabled = paginaActual < totalPaginas;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void btnSiguiente_Click_1(object sender, EventArgs e)
        {
            if (paginaActual < totalPaginas)
            {
                paginaActual++;
                CargarFacturas();
            }
        }

        private void btnAnterior_Click_1(object sender, EventArgs e)
        {
            if (paginaActual > 1)
            {
                paginaActual--;
                CargarFacturas();
            }
        }

        private void SeleccionarCheckBoxEnDataGridView(bool seleccionarTodo = true)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // Puedes aplicar condiciones aquí si no quieres seleccionar todo
                row.Cells["Seleccionar"].Value = seleccionarTodo;
            }
        }

        private void DeseleccionarTodos()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells["Seleccionar"].Value = false;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarDataGridView();
        }

        // Función para limpiar el DataGridView
        private void LimpiarDataGridView()
        {
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
        }



        private static string login(cl_login usuariologin)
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

                    Console.WriteLine("Logged in successfully.");
                    return responseInstance.SessionId;


                }

            }
            catch (Exception ex)
            { return null; }



        }
        private static void Logout(cl_login cl, string sessionId)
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
                Console.WriteLine("An error occurred during logout: " + ex.Message);
            }
        }
        private void btnprocesar_Click(object sender, EventArgs e)
        {

           

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                bool estaSeleccionado = false;

                if (row.Cells["Seleccionar"].Value != null)
                {
                    estaSeleccionado = Convert.ToBoolean(row.Cells["Seleccionar"].Value);
                }

                if (estaSeleccionado)
                {
                    string res = "";
                    // Aquí extraes los datos necesarios
                    string cliente = row.Cells["cliente"].Value?.ToString();
                    string numeroFactura = row.Cells["numerofactura"].Value?.ToString();
                    string numeroAutorizacion = row.Cells["numeroautorizacion"].Value?.ToString();
                    string valorTotal = row.Cells["valortotalfactura"].Value?.ToString();

                    JArray listinvoice = new JArray();
                    JArray listcheck = new JArray();

                    //**** Grabo factura  *****//
                    JObject cabecera = new JObject
                        {   {"DocDate",row.Cells["fecha"].Value?.ToString()},
                            {"DocDueDate",row.Cells["fecha"].Value?.ToString()},
                            {"CardCode","C" + row.Cells["idcliente"].Value?.ToString()},
                            {"NumAtCard", row.Cells["numerofactura"].Value?.ToString() },
                            {"DocTotal", row.Cells["valortotalfactura"].Value?.ToString()},
                            {"Comments","VENTAS" },
                            {"JournalMemo","VENTAS" },
                            {"Series", "83" },
                         //   {"Series", row.Cells["Series"].Value?.ToString() },
                            {"TaxDate", row.Cells["cliente"].Value?.ToString() },
                            {"FederalTaxID", row.Cells["idcliente"].Value?.ToString()},
                            {"DiscountPercent",0},
                         //   {"DiscountPercent", row.Cells["porcentajedescuento"].Value?.ToString()},
                            {"VatSum", System.Convert.ToDecimal(row.Cells["valortotalfactura"].Value?.ToString()) },
                            {"DocTotalSys", System.Convert.ToDecimal(row.Cells["valortotalfactura"].Value?.ToString())},
                            {"FolioPrefixString","FV"},
                            {"FolioNumber",  System.Convert.ToInt32(row.Cells["folio"].Value?.ToString()) },
                            {"PayToCode", "PRINCIPAL" },
                            {"TotalDiscount", 0},
                       //     {"TotalDiscount", System.Convert.ToDecimal(row.Cells["valordescuento"].Value?.ToString()) },
                            {"U_NUM_AUTOR", row.Cells["numeroautorizacion"].Value?.ToString() },
                            {"U_Exx_IP_Pago", "01" },
                            {"U_Exx_IP_Pais", "593" },
                            {"U_tipo_comprob", "18" },
                            {"U_DOC_DECLARABLE", "S" },
                            {"U_EXX_PV", "Pista" },
                            {"U_EXX_SISTEMA", "Zencillo" },
                            {"U_SER_EST",  "001" },
                            {"U_SER_PE", "001"}
                            //{"U_SER_EST",  row.Cells["numerofactura"].Value?.ToString().Substring(0,3) },
                            //{"U_SER_PE", row.Cells["numerofactura"].Value?.ToString().Substring(3,3)},

                          };
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        using (MySqlCommand cmd = new MySqlCommand("sp_detalle_factura_cliente", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                           cmd.Parameters.AddWithValue("@p_idfactura", System.Convert.ToDecimal(row.Cells["idfactura"].Value?.ToString()));
                          //  cmd.Parameters.AddWithValue("@p_idfactura", 103897899);
                            //103897899
                            var reader = cmd.ExecuteReader();
                            while (reader.Read())
                            {   JObject detinvoice = new JObject
                                {
                                        {"ItemCode", reader.GetString("ItemCode") },
                                        {"Quantity",  reader.GetDecimal("Quantity")},
                                        {"Price", reader.GetDecimal("Price") },
                                        {"PriceAfterVAT", reader.GetDecimal("PriceAfterVAT") },
                                        {"VatGroup",reader.GetString("TaxCode") },
                                        {"LineTotal", reader.GetDecimal("LineTotal")},
                                        {"TaxTotal",reader.GetDecimal("TaxTotal") },
                                        {"UnitPrice",reader.GetDecimal("UnitPrice") },
    
                                   };
                                listinvoice.Add(detinvoice);
                            }
                        }
                    }
                    cabecera.Add("DocumentLines", listinvoice);
                    cl_login cl = new cl_login();
                    var respuesta = login(cl);
                    if (respuesta != null)
                        {
                                res = GrabarFactura(cl, respuesta, cabecera);
                                if (res != null) {
                            // se actualiza 
                                CambiarEstadoFactura(
                                    System.Convert.ToInt32(row.Cells["idfactura"].Value?.ToString())
                                    , 1
                                    , connectionString
                                    )
;                               }

                        }
                    //****************************************

                    //*** GrabarFactura Pago ***//




                    //InvoiceRepository cl_pagos = new InvoiceRepository(connectionString);


                    //var result = cl_pagos.Getpagosfacturas(System.Convert.ToInt32(row.Cells["idfactura"].Value?.ToString()));
                    //foreach (DataRow row_ in result.Rows)
                    //{
                    //    Console.WriteLine($"Factura: {row_["idfactura"]}, Total: {row_["valortotalfactura"]}");
                    //}

                    if (row.Cells["formapago"].Value?.ToString() == "Efectivo")
                    {

                        Cl_orct cabecerapago = new Cl_orct();
                        cabecerapago.CardCode = "C" + row.Cells["idcliente"].Value?.ToString();
                        cabecerapago.DocDate = DateTime.UtcNow;
                        cabecerapago.CashAccount = "11010101";
                        cabecerapago.Series = 21;
                        cabecerapago.TaxDate = DateTime.Parse(row.Cells["fecha"].Value?.ToString());
                        cabecerapago.CashSum = System.Convert.ToDecimal(row.Cells["valortotalfactura"].Value?.ToString());

                        List<cl_PaymentInvoices> lstfacturas = new List<cl_PaymentInvoices>();
                        cl_PaymentInvoices factura = new cl_PaymentInvoices();
                        int AbsEntry = int.Parse(res);
                        //  int DocNum = int.Parse(oRss.Fields.Item("U_DocNum").Value.ToString());
                        factura.DocEntry = AbsEntry;
                        //   factura.DocNum = DocNum;
                        factura.AppliedSys = System.Convert.ToDecimal(row.Cells["valortotalfactura"].Value?.ToString());
                        factura.SumApplied = System.Convert.ToDecimal(row.Cells["valortotalfactura"].Value?.ToString());
                        lstfacturas.Add(factura);
                        string respuesta2 = GrabarPagoRecibidos(cl, respuesta, cabecerapago, lstfacturas);


                    }

                    else {
                        if (row.Cells["formapago"].Value?.ToString() == "Tarjeta Credito")
                        {

                            Cl_orct cabecerapago = new Cl_orct();
                            cabecerapago.CardCode = "C" + row.Cells["idcliente"].Value?.ToString();
                            cabecerapago.DocDate = DateTime.UtcNow;
                            cabecerapago.CashAccount = null;
                            cabecerapago.Series = 21;
                            cabecerapago.TaxDate = DateTime.Parse(row.Cells["fecha"].Value?.ToString());
                            cabecerapago.CashSum = 0;

                            List<cl_PaymentInvoices> lstfacturas = new List<cl_PaymentInvoices>();
                            cl_PaymentInvoices factura = new cl_PaymentInvoices();
                            int AbsEntry = int.Parse(res);
                            factura.DocEntry = AbsEntry;
                            factura.AppliedSys = System.Convert.ToDecimal(row.Cells["valortotalfactura"].Value?.ToString());
                            factura.SumApplied = System.Convert.ToDecimal(row.Cells["valortotalfactura"].Value?.ToString());
                            lstfacturas.Add(factura);


                            List<CL_PaymentCreditCard> lstcreditcard = new List<CL_PaymentCreditCard>();
                            CL_PaymentCreditCard ccard = new CL_PaymentCreditCard();
                            ccard.CreditCard = 3; // Visa, Mastercard, etc. (según tu configuración SAP)
                            ccard.CreditAcct = "11010301";
                            ccard.CreditCardNumber = row.Cells["numerofactura"].Value?.ToString();
                            ccard.CardValidUntil = DateTime.Now.AddYears(2);
                            ccard.VoucherNum = row.Cells["numerofactura"].Value?.ToString();
                            ccard.CreditSum = System.Convert.ToDecimal(row.Cells["valortotalfactura"].Value?.ToString());
                            ccard.UTipoCompSRI = "18";
                            ccard.UCxsNumVoucher = row.Cells["numerofactura"].Value?.ToString();
                            ccard.UCxsAutVoucher = row.Cells["numerofactura"].Value?.ToString();
                            ccard.UCxsNumLote = "L" + row.Cells["numerofactura"].Value?.ToString();
                            lstcreditcard.Add(ccard);
                            string respuesta2 = GrabarPagoRecibidosCreditCard(cl, respuesta, cabecerapago, lstfacturas, lstcreditcard);
                        }




                    }


                    ///////////////////////////////////////


                    }


            }



        }

        private static string GrabarFactura(cl_login cl, string sessionId, JObject cabecera)
        {
            string postingUrl = cl.url + "/b1s/v1/Invoices";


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

                        Console.WriteLine(string.Format("Sales Order added successfully with DocEntry = {0} and DocNum = {1}", docEntry, docNum));
                        return docEntry.ToString();
                    }
                    else
                    {
                        Console.WriteLine("Failed to add Sales Order. Status code: " + response.StatusCode);
                        return "0";
                    }
                }


            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while adding the Sales Order: " + ex.Message);
                return "0";

            }




        }

        private void chckgrid_CheckedChanged(object sender, EventArgs e)
        {
            if (chckgrid.Checked)
            {
                SeleccionarCheckBoxEnDataGridView(true);
            }
            else
            {
                SeleccionarCheckBoxEnDataGridView(false);
            }

        }

        public void CambiarEstadoFactura(long idFactura, int nuevoEstado, string conexion)
        {
            using (MySqlConnection conn = new MySqlConnection(conexion))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("sp_actualizar_estado_factura", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_idfactura", idFactura);
                cmd.Parameters.AddWithValue("@p_estado", nuevoEstado);

                cmd.ExecuteNonQuery();
            }
        }

        public string GrabarPagoRecibidos(cl_login cl, string sessionId, Cl_orct cabecera_, List<cl_PaymentInvoices> facturas_)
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

        public string GrabarPagoRecibidosCreditCard(cl_login cl, string sessionId, Cl_orct cabecera_
            , List<cl_PaymentInvoices> facturas_
            , List<CL_PaymentCreditCard> CreditCard_
            )
        {
            string postingUrl = cl.url + "/b1s/v1/IncomingPayments";
            JArray listinvoice = new JArray();
            JArray listcheck = new JArray();
            JArray listCreditcard = new JArray();

            foreach (var citem in CreditCard_)
            {
                JObject lCreditcard = new JObject
                {   {"CreditCard" , citem.CreditCard }, // Visa, Mastercard, etc. (según tu configuración SAP)
                    {"CreditAcct" , citem.CreditAcct },
                    {"CreditCardNumber" , citem.CreditCardNumber },
                    {"CardValidUntil" , citem.CardValidUntil },
                    {"VoucherNum" , citem.VoucherNum },
                    {"CreditSum" , citem.CreditSum  },
                
                  /*  {"UCxsNumVoucher",citem.UNumVoucher },
                    {"UCxsAutVoucher",citem.UCxsAutVoucher },
                    {"UCxsNumLote", citem.UCxsNumLote },*/
                   
                };
                listCreditcard.Add(lCreditcard);
            }
            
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
            cabecera.Add("PaymentCreditCards", listCreditcard);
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


    }
}