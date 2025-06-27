using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Winfacturas
{
   public  class Cl_factura
    {

        public string GrabarFactura(cl_login cl)
        {
            return "";
        
        }
    }


    //public string GrabarPagoRecibido(cl_login cl, string sessionId, Cl_ORCT cabecera_, List<cl_PaymentChecks> cheques_, List<cl_PaymentInvoices> facturas_)
    //{
    //    string postingUrl = cl.url + "/b1s/v1/IncomingPayments";



    //    JArray listinvoice = new JArray();
    //    JArray listcheck = new JArray();

    //    foreach (var item in cheques_)
    //    {
    //        JObject cheque = new JObject
    //        {
    //                            { "LineNum", 0 },
    //                            { "DueDate", item.DueDate },
    //                            { "CheckNumber", item.CheckNumber },
    //                            { "BankCode", "" },
    //                            { "Branch", "" },
    //                            {"Details", null },
    //                            {"Trnsfrable", "tYES" },
    //                            {"CheckSum", item.CheckSum },
    //                            {"Currency", "USD" },
    //                            {"CountryCode", ""},
    //                            {"CheckAccount", item.CheckAccount },
    //                            {"ManualCheck", "tNO" },
    //                            {"FiscalID", null },
    //                            {"OriginallyIssuedBy", null },
    //                            {"Endorse", "tNO" },
    //                            {"EndorsableCheckNo", null },
    //                            {"ECheck", "tNO" },
    //                            {"U_POSTFECHADO", "S" }

    //        };
    //        listcheck.Add(cheque);
    //    }
    //    foreach (var item in facturas_)
    //    {
    //        JObject invoice = new JObject
    //            {
    //                            { "LineNum", 0 },
    //                            { "DocEntry", item.DocEntry },
    //                            {"DocNum", item.DocNum },
    //                            {"SumApplied", item.SumApplied },
    //                            {"AppliedFC", 0.0},
    //                            {"AppliedSys", item.SumApplied},
    //                            {"DocRate", 0.0 },
    //                            {"DocLine", 0 },
    //                            {"InvoiceType","it_Invoice" },
    //                            {"DiscountPercent", 0.0 },
    //                            {"PaidSum", 0.0 },
    //                            {"InstallmentId", 1 },

    //            };
    //        listinvoice.Add(invoice);
    //    }
    //    JObject cabecera = new JObject
    //        {   {"DocType","rCustomer"},
    //            {"DocDate",cabecera_.DocDate},
    //            {"CardCode", cabecera_.CardCode},
    //            {"CashAccount", null },
    //            {"DocCurrency", "USD" },
    //            {"CashSum", 0.0 },
    //            {"CheckAccount", cabecera_.CheckAccount},
    //            {"TransferAccount", null },
    //            {"TransferSum", 0.0 },
    //            {"TransferDate", null },
    //            {"TransferReference", null },
    //            {"LocalCurrency", "tNO" },
    //            {"DocRate", 0.0 },
    //            {"Reference1","POSFECHADO" },
    //            { "Reference2", null},
    //            {"CounterReference", null },
    //            {"Remarks", null },
    //            {"ApplyVAT", "tNO" },
    //            {"TaxDate",cabecera_.TaxDate },
    //            {"Series", cabecera_.Series },
              
    //        //        new JProperty("PaymentInvoices", new JArray())
            
    //        };
    //    cabecera.Add("PaymentChecks", listcheck);
    //    cabecera.Add("PaymentInvoices", listinvoice);

    //    try
    //    {
    //        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(postingUrl);
    //        request.Method = "POST";
    //        request.KeepAlive = true;
    //        request.ContentType = "application/json";
    //        request.Accept = "application/json";
    //        request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
    //        request.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
    //        request.ServicePoint.Expect100Continue = false;
    //        using (var streamWriter = new StreamWriter(request.GetRequestStream()))
    //        {
    //            streamWriter.Write(cabecera);
    //            streamWriter.Flush();
    //            streamWriter.Close();
    //        }
    //        using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
    //        {
    //            var result = "";
    //            using (var streamReader = new StreamReader(response.GetResponseStream()))
    //            {
    //                result = streamReader.ReadToEnd();
    //            }

    //            if (response.StatusCode == HttpStatusCode.Created)
    //            {
    //                JObject jsonObject = JObject.Parse(result);

    //                // Extract the meaningful values
    //                int docEntry = (int)jsonObject["DocEntry"];
    //                int docNum = (int)jsonObject["DocNum"];

    //                Console.WriteLine(string.Format("Sales Order added successfully with DocEntry = {0} and DocNum = {1}", docEntry, docNum));
    //                return docEntry.ToString();
    //            }
    //            else
    //            {
    //                Console.WriteLine("Failed to add Sales Order. Status code: " + response.StatusCode);
    //                return "0";
    //            }
    //        }


    //    }
    //    catch (Exception ex)
    //    {
    //        Console.WriteLine("An error occurred while adding the Sales Order: " + ex.Message);
    //        return "0";

    //    }




    //}

}
