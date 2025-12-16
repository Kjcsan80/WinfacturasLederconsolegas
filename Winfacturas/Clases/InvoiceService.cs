using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Winfacturas.Clases
{
    public class InvoiceService
    {
        private readonly SapInvoiceService _sapService;
        private readonly cl_login _cl;
        private const int MaxIntentos = 5;

        public InvoiceService(SapInvoiceService sapService, cl_login cl)
        {
            _sapService = sapService;
            _cl = cl;
           }


        public async Task ProcesarFacturasAsync(JArray itemsArray)
        {
            try
            {
                int intento = 0;
                var sberror = new StringBuilder("Errores:");

                while (intento < MaxIntentos)
                {
                    if (itemsArray == null || !itemsArray.Any())
                    {
                        Console.WriteLine("✅ No hay facturas pendientes.");
                        break;
                    }

                   

                    try
                    {
                        string respuestaBatch = await _sapService.InvoiceBatchWithSessionManagement(itemsArray, _cl);
                        var result = InvoiceBatchParser.ParseInvoiceBatchResponse(respuestaBatch);

                        // Manejo de éxitos
                        foreach (var ok in result.Success)
                        {
                            Console.WriteLine($"✅ Factura creada: DocEntry={ok.Item1}, CardCode={ok.Item2}");
                            // _facturaMysql.ActualizarEstadoFactura(ok.Item2, 1); // Actualiza estado en tu DB
                        }

                        // Manejo de errores
                        foreach (var err in result.Errors)
                        {
                            Console.WriteLine($"❌ Error factura {err.Item1}: {err.Item2}");
                            sberror.AppendLine(err.Item1);

                            if (!string.IsNullOrEmpty(err.Item2))
                            {
                                // _facturaMysql.ActualizarEstadoFactura(err.CardCode, 0);
                            }
                        }

                        break; // Si todo salió bien, salimos del while
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"⚠️ Error batch: {ex.Message}");
                        intento++;
                    }
                }

                if (intento >= MaxIntentos)
                {
                    Console.WriteLine($"⚠️ Se alcanzó el límite de {MaxIntentos} intentos. Deteniendo proceso.");
                    // await GmailHelper.SendBatchResponseViaGmailAsync(sberror.ToString());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error procesando facturas: {ex.Message}");
            }
        }




    }
}
