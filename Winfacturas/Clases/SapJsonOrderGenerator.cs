using System;
using System.Data;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Globalization;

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
                U_EXX_TURNO = row["idturno"].ToString()
              

            });

            return JsonConvert.SerializeObject(order, Formatting.Indented);
        }

    }



}
