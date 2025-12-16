using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

namespace Winfacturas.Clases
{
    
    public class InvoiceBatchParser
    {
        public class InvoiceBatchResult
        {
            public List<Tuple<int, string>> Success { get; set; } = new List<Tuple<int, string>>();
            public List<Tuple<string, string>> Errors { get; set; } = new List<Tuple<string, string>>();
        }

        public static InvoiceBatchResult ParseInvoiceBatchResponse(string batchResponse)
        {
            var result = new InvoiceBatchResult();

            // Separar cada parte del multipart (respuesta del $batch de SAP)
            var parts = Regex.Split(batchResponse, @"--batchresponse_[^\r\n]+");

            foreach (var part in parts)
            {
                if (string.IsNullOrWhiteSpace(part))
                    continue;

                // Buscar JSON dentro de la parte
                var jsonMatch = Regex.Match(part, @"\{[\s\S]*\}");
                if (!jsonMatch.Success)
                    continue;

                var jsonText = jsonMatch.Value;

                try
                {
                    var json = JObject.Parse(jsonText);

                    // ✅ Caso éxito
                    if (json["DocEntry"] != null)
                    {
                        int docEntry = json["DocEntry"].Value<int>();
                        string cardCode = json["CardCode"] != null ? json["CardCode"].ToString() : "";

                        result.Success.Add(new Tuple<int, string>(docEntry, cardCode));
                    }
                    else
                    {
                        // ❌ Caso error
                        string errorMessage = json.SelectToken("error.message.value") != null
                            ? json.SelectToken("error.message.value").ToString()
                            : "Error desconocido";

                        string cardCode = "";

                        // Si el error menciona un CardCode, extraerlo (ej: "'C0904307998'")
                        var matchCard = Regex.Match(errorMessage, @"'C\d+'");
                        if (matchCard.Success)
                            cardCode = matchCard.Value.Trim('\'');

                        result.Errors.Add(new Tuple<string, string>(errorMessage, cardCode));
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("⚠️ Error parseando parte batch: " + ex.Message);
                }
            }

            return result;
        }
    }


}
