using System;
using System.Data;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Drawing.Imaging;

namespace Lederconsole.Modelos
{

    public class SapOrderLine
    {
        public string ItemCode { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string TaxCode { get; set; }
        public string WarehouseCode { get; set; }
        public string U_EXX_Placa { get; set; }
        public string U_EXX_STC { get; set; }
        public string U_EXX_CONS { get; set; }

        public string CostingCode { get; set; }
        public string CostingCode2 { get; set; }
        public string U_EXX_ESTA { get; set; }
         public string U_EXX_TURNO { get; set; }
        public string TreeType { get; set; }
    }

    public class SapOrder
    {
        public string Series { get; set; }
        public string CardCode { get; set; }
        public string DocDate { get; set; }
        public string TaxDate { get; set; }
        public string DocDueDate { get; set; }
        public string Comments { get; set; }
       
        public string NumAtCard { get; set; }
        public List<SapOrderLine> DocumentLines { get; set; }
    }

    public class SapJsonOrderGenerator
    {

        private readonly string _serviceLayerUrl;
        private readonly string _sessionId;

        // 🔵 Cache BOM por ItemCode
        private readonly Dictionary<string, List<JObject>> _bomCache
            = new Dictionary<string, List<JObject>>();

        public SapJsonOrderGenerator(string serviceLayerUrl, string sessionId)
        {
            _serviceLayerUrl = serviceLayerUrl;
            _sessionId = sessionId;
        }

        public string GenerarJson(DataRow row)
        {
            if (row == null)
                return null;

            string docdate = "";
            if (DateTime.TryParse(DateTime.UtcNow.ToString(), out DateTime parsedDate1))
            { docdate = parsedDate1.ToString("yyyyMMdd"); }

            var order = new SapOrder
            {
                Series = row["series"].ToString(),
                CardCode = row["CardCode"].ToString(),
                DocDate = Convert.ToDateTime(row["DocDate"]).ToString("yyyy-MM-dd"),

                //docdate,
                DocDueDate = docdate,
                //Convert.ToDateTime(row["DocDueDate"]).ToString("yyyy-MM-dd"),
                TaxDate = Convert.ToDateTime(row["DocDate"]).ToString("yyyy-MM-dd"),
                Comments = "Orden creada desde Api Zencillo",
                NumAtCard = row["ClaveUnica"].ToString(),
                DocumentLines = new List<SapOrderLine>()
            };

            // Cada DataRow representa una línea de la orden
            order.DocumentLines.Add(new SapOrderLine
            {


                ItemCode = row["ItemCode"].ToString(),
                Quantity = Convert.ToDecimal(row["Quantity"]),
                UnitPrice = Convert.ToDecimal(row["UnitPrice"]),
                TaxCode = row["TaxCode"].ToString(),
                U_EXX_Placa = row["U_EXX_Placa"].ToString(),
                WarehouseCode = row["WarehouseCode"].ToString(),
                U_EXX_STC = row["U_EXX_STC"].ToString(),
                U_EXX_CONS = row["idfactura"].ToString(),
                CostingCode = row["OcrCode"].ToString(),
                CostingCode2 = row["OcrCode2"].ToString(),
                U_EXX_ESTA = row["OcrCode"].ToString(),
                U_EXX_TURNO = row["idturno"].ToString(),
               


            });

            return JsonConvert.SerializeObject(order, Formatting.Indented);
        }


        public async Task<string> GenerarJsonAsync(DataRow row)
        {
            if (row == null)
                return null;

            var order = new JObject
            {
                ["Series"] = row["series"]?.ToString(),
                ["CardCode"] = row["CardCode"]?.ToString(),
                ["DocDate"] = Convert.ToDateTime(row["DocDate"]).ToString("yyyy-MM-dd"),
                ["DocDueDate"] = DateTime.Now.ToString("yyyy-MM-dd"),
                ["TaxDate"] = Convert.ToDateTime(row["DocDate"]).ToString("yyyy-MM-dd"),
                ["Comments"] = "Orden creada desde Api Zencillo",
                ["NumAtCard"] = row["ClaveUnica"]?.ToString(),
                ["DocumentLines"] = new JArray()
            };

            var documentLines = (JArray)order["DocumentLines"];

            string itemCode = row["ItemCode"]?.ToString();
            decimal quantity = row["Quantity"] != DBNull.Value
                ? Convert.ToDecimal(row["Quantity"])
                : 0;

            decimal price = row["UnitPrice"] != DBNull.Value
                ? Convert.ToDecimal(row["UnitPrice"])
                : 0;

            string warehouse = row["WarehouseCode"]?.ToString();
            string taxCode = row["TaxCode"]?.ToString();
            string sucursal = row["OcrCode"]?.ToString();
            string departamento = row["OcrCode2"]?.ToString();
            string placa = row["U_EXX_Placa"]?.ToString();
            string  estacion = row["U_EXX_STC"].ToString();
            string  consecutivo = row["idfactura"].ToString();
            string turno = row["idturno"].ToString();

            var hijos = await ObtenerHijosBOMAsync(
                itemCode,
                quantity,
                warehouse, _sessionId,
                sucursal,
                departamento,consecutivo,placa,estacion);

            if (hijos.Any())
            {
                // 🔵 Padre BOM
                documentLines.Add(new JObject
                {
                    ["ItemCode"] = itemCode,
                    ["Quantity"] = quantity,
                    ["Price"] = price,
                    ["WarehouseCode"] = warehouse,
                    ["VatGroup"] = taxCode,
                    ["CostingCode"] = sucursal,
                    ["CostingCode2"] = departamento,
                    ["U_EXX_Placa"] = placa,
                    ["U_EXX_STC"]=estacion,
                    ["U_EXX_CONS"]=consecutivo,
                    ["U_EXX_ESTA"] = sucursal,
                    ["U_EXX_TURNO"]=turno,
                    ["TreeType"] = "iSalesTree"
                });

                // 🟢 Hijos
                foreach (var hijo in hijos)
                    documentLines.Add(hijo);
            }
            else
            {
                // 🟢 Item normal (sin TreeType)
                documentLines.Add(new JObject
                {
                    ["ItemCode"] = itemCode,
                    ["Quantity"] = quantity,
                    ["Price"] = price,
                    ["WarehouseCode"] = warehouse,
                    ["VatGroup"] = taxCode,
                    ["CostingCode"] = sucursal,
                    ["CostingCode2"] = departamento,
                    ["U_EXX_Placa"] = placa,
                    ["U_EXX_STC"] = estacion,
                    ["U_EXX_CONS"] = consecutivo,
                    ["U_EXX_ESTA"] = sucursal,
                    ["U_EXX_TURNO"] = turno,
                });
            }

            return JsonConvert.SerializeObject(order, Formatting.Indented);
        }

        public async Task<string> GenerarJsonAsync(List<DataRow> rows)
        {
            if (rows == null || rows.Count == 0) return null;

            var firstRow = rows.First();

            var order = new JObject
            {
                ["Series"] = firstRow["series"]?.ToString(),
                ["CardCode"] = firstRow["CardCode"]?.ToString(),
                ["DocDate"] = Convert.ToDateTime(firstRow["DocDate"]).ToString("yyyy-MM-dd"),
                ["DocDueDate"] = DateTime.Now.ToString("yyyy-MM-dd"),
                ["TaxDate"] = Convert.ToDateTime(firstRow["DocDate"]).ToString("yyyy-MM-dd"),
                ["Comments"] = "Orden creada desde Api Zencillo",
                ["NumAtCard"] = firstRow["ClaveUnica"]?.ToString(),
                ["DocumentLines"] = new JArray()
            };

            var documentLines = (JArray)order["DocumentLines"];

            foreach (var row in rows)
            {
                string itemCode = row["ItemCode"]?.ToString();
                decimal quantity = Convert.ToDecimal(row["Quantity"]);
                decimal price = Convert.ToDecimal(row["UnitPrice"]);
                string warehouse = row["WarehouseCode"]?.ToString();
                string taxCode = row["TaxCode"]?.ToString();
                string sucursal = row["OcrCode"]?.ToString();
                string departamento = row["OcrCode2"]?.ToString();
                string placa = row["U_EXX_Placa"]?.ToString();
                string estacion = row["U_EXX_STC"]?.ToString();
                string consecutivo = row["idfactura"]?.ToString();
                string turno = row["idturno"]?.ToString();

                var hijos = await ObtenerHijosBOMAsync(itemCode, quantity, warehouse, _sessionId, sucursal, departamento, consecutivo, placa,estacion);

                if (hijos.Any())
                {
                    // PADRE BOM
                    documentLines.Add(new JObject
                    {
                        ["ItemCode"] = itemCode,
                        ["Quantity"] = quantity,
                        ["Price"] = price,
                        ["WarehouseCode"] = warehouse,
                        ["VatGroup"] = taxCode,
                        ["CostingCode"] = sucursal,
                        ["CostingCode2"] = departamento,
                        ["U_EXX_Placa"] = placa,
                        ["U_EXX_STC"] = estacion,
                        ["U_EXX_CONS"] = consecutivo,
                        ["U_EXX_ESTA"] = sucursal,
                        ["U_EXX_TURNO"] = turno,
                        ["TreeType"] = "iSalesTree"
                    });
                    // HIJOS
                    foreach (var hijo in hijos) documentLines.Add(hijo);
                }
                else
                {
                    // ITEM NORMAL
                    documentLines.Add(new JObject
                    {
                        ["ItemCode"] = itemCode,
                        ["Quantity"] = quantity,
                        ["Price"] = price,
                        ["WarehouseCode"] = warehouse,
                        ["VatGroup"] = taxCode,
                        ["CostingCode"] = sucursal,
                        ["CostingCode2"] = departamento,
                        ["U_EXX_Placa"] = placa,
                        ["U_EXX_STC"] = estacion,
                        ["U_EXX_CONS"] = consecutivo, // Siguiendo tu regla de negocio
                        ["U_EXX_ESTA"] = sucursal,
                        ["U_EXX_TURNO"] = turno
                    });
                }
            }
            return JsonConvert.SerializeObject(order, Formatting.Indented);
        }


        //public async Task<string> GenerarJsonAsync(List<DataRow> rows)
        //{
        //    if (rows == null || rows.Count == 0)
        //        return null;

        //    var firstRow = rows.First();

        //    var order = new JObject
        //    {
        //        ["Series"] = firstRow["series"]?.ToString(),
        //        ["CardCode"] = firstRow["CardCode"]?.ToString(),
        //        ["DocDate"] = Convert.ToDateTime(firstRow["DocDate"]).ToString("yyyy-MM-dd"),
        //        ["DocDueDate"] = DateTime.Now.ToString("yyyy-MM-dd"),
        //        ["TaxDate"] = Convert.ToDateTime(firstRow["DocDate"]).ToString("yyyy-MM-dd"),
        //        ["Comments"] = "Orden creada desde Api Zencillo",
        //        ["NumAtCard"] = firstRow["ClaveUnica"]?.ToString(),
        //        ["DocumentLines"] = new JArray()
        //    };

        //    var documentLines = (JArray)order["DocumentLines"];

        //    foreach (var row in rows)
        //    {
        //        string itemCode = row["ItemCode"]?.ToString();
        //        decimal quantity = Convert.ToDecimal(row["Quantity"]);
        //        decimal price = Convert.ToDecimal(row["UnitPrice"]);
        //        string warehouse = row["WarehouseCode"]?.ToString();
        //        string taxCode = row["TaxCode"]?.ToString();
        //        string sucursal = row["OcrCode"]?.ToString();
        //        string departamento = row["OcrCode2"]?.ToString();

        //        var hijos = await ObtenerHijosBOMAsync(
        //            itemCode,
        //            quantity,
        //            warehouse,
        //            sucursal,
        //            departamento);

        //        if (hijos.Any())
        //        {
        //            // 🔵 PADRE BOM
        //            documentLines.Add(new JObject
        //            {
        //                ["ItemCode"] = itemCode,
        //                ["Quantity"] = quantity,
        //                ["Price"] = price,
        //                ["WarehouseCode"] = warehouse,
        //                ["VatGroup"] = taxCode,
        //                ["CostingCode"] = sucursal,
        //                ["CostingCode2"] = departamento,
        //                ["TreeType"] = "iSalesTree"
        //            });

        //            // 🟢 HIJOS
        //            foreach (var hijo in hijos)
        //                documentLines.Add(hijo);
        //        }
        //        else
        //        {
        //            // 🟢 ITEM NORMAL
        //            documentLines.Add(new JObject
        //            {
        //                ["ItemCode"] = itemCode,
        //                ["Quantity"] = quantity,
        //                ["Price"] = price,
        //                ["WarehouseCode"] = warehouse,
        //                ["VatGroup"] = taxCode,
        //                ["CostingCode"] = sucursal,
        //                ["CostingCode2"] = departamento
        //            });
        //        }
        //    }

        //    return JsonConvert.SerializeObject(order, Formatting.Indented);
        //}




        private async Task<List<JObject>> ObtenerHijosBOMAsync(
          string itemCode,
          decimal cantidadPadre,
          string warehousePadre,
          string sessionId,
          string sucursal,
          string departamento,string consecutivo,string placa,string estacion
            )
        {
            var lista = new List<JObject>();

            try
            {
                // 🔐 IMPORTANTE: escapar itemCode
                string safeItemCode = Uri.EscapeDataString(itemCode);

                string url = $"https://192.168.11.254:50000/b1s/v1/ProductTrees('{safeItemCode}')";

                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";
                request.ContentType = "application/json";
                request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
                request.ServerCertificateValidationCallback += (s, c, ch, ssl) => true;

                using (var response = (HttpWebResponse)await request.GetResponseAsync())
                using (var stream = response.GetResponseStream())
                using (var reader = new StreamReader(stream))
                {
                    string json = await reader.ReadToEndAsync();
                    var obj = JObject.Parse(json);

                    var lineas = obj["ProductTreeLines"] as JArray;

                    if (lineas == null || lineas.Count == 0)
                        return lista;

                    foreach (var linea in lineas)
                    {
                        decimal cantidadHijo =
                            Convert.ToDecimal(linea["Quantity"]) * cantidadPadre;

                        lista.Add(new JObject
                        {
                            ["ItemCode"] = linea["ItemCode"]?.ToString(),
                            ["Quantity"] = cantidadHijo,
                            ["WarehouseCode"] = warehousePadre,
                            ["CostingCode"] = sucursal,
                            ["CostingCode2"] = departamento,
                            ["U_EXX_Placa"] = placa,
                            ["U_EXX_CONS"] = consecutivo,
                            ["U_EXX_STC"] = estacion,
                            ["TreeType"] = "iIngredient"
                        });
                    }
                }
            }
            catch (WebException ex)
            {
                if (ex.Response is HttpWebResponse errorResponse)
                {
                    // ✅ 404 → No es BOM (normal)
                    if (errorResponse.StatusCode == HttpStatusCode.NotFound)
                        return lista;

                    // 🔐 401 → sesión vencida
                    if (errorResponse.StatusCode == HttpStatusCode.Unauthorized)
                        throw new Exception("Sesión SAP expirada");

                    // 🔴 Otro error real
                    using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                    {
                        string errorText = await reader.ReadToEndAsync();
                        throw new Exception($"Error SAP BOM: {errorText}");
                    }
                }

                throw;
            }

            return lista;
        }





    }





}







