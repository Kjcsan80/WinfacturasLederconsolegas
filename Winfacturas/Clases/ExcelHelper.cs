using OfficeOpenXml;
using Newtonsoft.Json.Linq;
using System;
using System.IO;

namespace Winfacturas.Clases
{
    using OfficeOpenXml;
    using Newtonsoft.Json.Linq;
    using System;
    using System.IO;

    public static class ExcelHelper
    {

        public static void AgregarErrorExcel(string rutaExcel, JObject factura, string error)
        {
            string carpeta = Path.GetDirectoryName(rutaExcel);

            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            FileInfo archivo = new FileInfo(rutaExcel);

            using (ExcelPackage package = new ExcelPackage(archivo))
            {
                ExcelWorksheet ws = package.Workbook.Worksheets["Errores"];

                if (ws == null)
                {
                    ws = package.Workbook.Worksheets.Add("Errores");

                    string[] encabezados =
                    {
                "Fecha",
                "Error",
                "DocDate",
                "DocDueDate",
                "TaxDate",
                "CardCode",
                "NumAtCard",
                "Series",
                "Comments",
                "JournalMemo",
                "U_Exx_IP_Pago",
                "U_tipo_comprob",
                "U_NUM_AUTOR",
                "FederalTaxID",
                "U_EXX_SISTEMA",
                "U_EXX_PV",
                "DocTotal",
                "U_SER_EST",
                "U_SER_PE",
                "U_DOC_DECLARABLE",
                "FolioPrefixString",
                "FolioNumber"
            };

                    for (int i = 0; i < encabezados.Length; i++)
                    {
                        ws.Cells[1, i + 1].Value = encabezados[i];
                    }

                    ws.Row(1).Style.Font.Bold = true;
                }

                int fila = ws.Dimension == null ? 2 : ws.Dimension.End.Row + 1;

                ws.Cells[fila, 1].Value = DateTime.Now;
                ws.Cells[fila, 2].Value = error;
                ws.Cells[fila, 3].Value = factura["DocDate"]?.ToString();
                ws.Cells[fila, 4].Value = factura["DocDueDate"]?.ToString();
                ws.Cells[fila, 5].Value = factura["TaxDate"]?.ToString();
                ws.Cells[fila, 6].Value = factura["CardCode"]?.ToString();
                ws.Cells[fila, 7].Value = factura["NumAtCard"]?.ToString();
                ws.Cells[fila, 8].Value = factura["Series"]?.ToObject<int?>() ?? 0;
                ws.Cells[fila, 9].Value = factura["Comments"]?.ToString();
                ws.Cells[fila, 10].Value = factura["JournalMemo"]?.ToString();
                ws.Cells[fila, 11].Value = factura["U_Exx_IP_Pago"]?.ToString();
                ws.Cells[fila, 12].Value = factura["U_tipo_comprob"]?.ToString();
                ws.Cells[fila, 13].Value = factura["U_NUM_AUTOR"]?.ToString();
                ws.Cells[fila, 14].Value = factura["FederalTaxID"]?.ToString();
                ws.Cells[fila, 15].Value = factura["U_EXX_SISTEMA"]?.ToString();
                ws.Cells[fila, 16].Value = factura["U_EXX_PV"]?.ToString();
                ws.Cells[fila, 17].Value = factura["DocTotal"]?.ToObject<decimal?>() ?? 0;
                ws.Cells[fila, 18].Value = factura["U_SER_EST"]?.ToString();
                ws.Cells[fila, 19].Value = factura["U_SER_PE"]?.ToString();
                ws.Cells[fila, 20].Value = factura["U_DOC_DECLARABLE"]?.ToString();
                ws.Cells[fila, 21].Value = factura["FolioPrefixString"]?.ToString();
                ws.Cells[fila, 22].Value = factura["FolioNumber"]?.ToString();

                if (ws.Dimension != null)
                {
                    ws.Cells[ws.Dimension.Address].AutoFitColumns();
                }

                package.Save();
            }
        }

    }
}
