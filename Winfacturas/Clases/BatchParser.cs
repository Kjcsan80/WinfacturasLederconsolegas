using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Winfacturas.Clases
{

    public class BatchParser
    {
        public class BatchResult
        {
            public List<string> SuccessCardCodes { get; set; } = new List<string>();
            public List<(string DocEntry, string NumAtCard, decimal DocTotal, DateTime  taxdate )> SuccessInvoices { get; set; } = new List<(string DocEntry, string NumAtCard, decimal DocTotal,DateTime taxdate)>();

            public List<string> ErrorMessages { get; set; } = new List<string>();
        }

        public static BatchResult ParseBatchResponse(string batchResponse)
        {
            var result = new BatchResult();

            // Separar partes por boundary (buscando la línea que empieza con --batchresponse_)
            var parts = Regex.Split(batchResponse, @"--batchresponse_[^\r\n]+");

            foreach (var part in parts)
            {
                if (string.IsNullOrWhiteSpace(part))
                    continue;

                // Buscar si hay un JSON
                var jsonMatch = Regex.Match(part, @"\{[\s\S]*\}");
                if (jsonMatch.Success)
                {
                    var jsonText = jsonMatch.Value;
                    try
                    {
                        var json = JObject.Parse(jsonText);

                        var NumAtCard = json["NumAtCard"]?.ToString();
                        var DocEntry = json["DocEntry"]?.ToString();
                       
                        decimal docTotal = 0;
                        DateTime taxdate = DateTime.UtcNow;

                        if (decimal.TryParse(json["DocTotal"]?.ToString(), out decimal resultados))
                        {
                            docTotal = resultados;
                        }

                        if (DateTime.TryParse(json["TaxDate"]?.ToString(), out DateTime taxdateString))
                        {
                            taxdate = taxdateString;
                        }

                        if (!string.IsNullOrEmpty(DocEntry))
                        {
                            // Agregar como tupla
                            result.SuccessInvoices.Add((DocEntry, NumAtCard ?? string.Empty, docTotal, taxdate));
                        }
                        else
                        {
                            // Capturar mensaje de error
                            var errorMessage = json["error"]?["message"]?["value"]?.ToString();
                            if (!string.IsNullOrEmpty(errorMessage))
                                result.ErrorMessages.Add(errorMessage);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error parseando parte batch: " + ex.Message);
                    }
                }
            }

            return result;
        }


        public static string ObtenerCardCodeError(string mensaje)
        {
            // Busca un código que empiece con C y tenga solo números después
            //   var match = Regex.Match(mensaje, @"C\d{}+'");
            var match = Regex.Match(mensaje, @"C\d{10}");
            if (match.Success)
            {
                // Quitar comillas simples
                return match.Value.Trim('\'');
            }

            return null;
        }


    }


}
