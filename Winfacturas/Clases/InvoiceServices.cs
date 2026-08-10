using MySqlX.XDevAPI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using System.Threading;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using static Org.BouncyCastle.Math.EC.ECCurve;
using Microsoft.VisualStudio.Services.CircuitBreaker;
using Microsoft.VisualStudio.Services.Users;
namespace Winfacturas.Clases
{
    public class InvoiceServices
    {
        private readonly cl_login _conexion;
        private readonly Login_ _login;
        private readonly clmysqlBusinessInvoices _bpmysql;
        private IColaPagosRepository _colaPagos;

        private string connectionStringSql = ConfigurationManager.AppSettings["connectionStringsql"];
        private readonly string _connectionStringSql;

        // 🔹 Campo para mantener la sesión de SAP
        private string _sessionId;

        public InvoiceServices(Login_ login)
        {
              _login = login ?? throw new ArgumentNullException(nameof(login));
            _conexion = new cl_login();
            _bpmysql = new clmysqlBusinessInvoices();

            _connectionStringSql =
                ConfigurationManager.AppSettings["connectionStringsql"]
                ?? throw new Exception(
                    "Falta la clave 'connectionStringsql' en App.config");

            _colaPagos = new ColaPagosRepository(_connectionStringSql);



    
        }

        public async Task ProcesarFacturasAsync(JArray facturas, string empresa)
        {
            if (facturas == null || facturas.Count == 0)
                return;

            const int MAX_PARALELO = 2; // SAP SAFE
            SemaphoreSlim semaphore = new SemaphoreSlim(MAX_PARALELO);

            int empresaInt = empresa == "ICG" ? 1 : 0;
            string session = null;

            var tasks = new List<Task>();

            try
            {
                session = _conexion.Cl_login(_login);
                if (string.IsNullOrEmpty(session))
                    throw new Exception("No se pudo iniciar sesión SAP");

                foreach (JObject factura in facturas)
                {
                    await semaphore.WaitAsync();

                    tasks.Add(Task.Run(async () =>
                    {
                        try
                        {
                            await ProcesarFacturaInternaAsync(
                                factura,
                                session,
                                empresaInt
                            );
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"❌ Error factura: {ex.Message}");
                        }
                        finally
                        {
                            semaphore.Release();
                        }
                    }));
                }

                await Task.WhenAll(tasks);
            }
            finally
            {
                if (!string.IsNullOrEmpty(session))
                {
                    _conexion.cl_logout(_login, session);
                    Console.WriteLine("🚪 Sesión SAP cerrada");
                }

                semaphore.Dispose();
            }
        }

        public string ObtenerSession()
        {
            if (string.IsNullOrEmpty(_sessionId))
            {
                _sessionId = _conexion.Cl_login(_login);

                if (string.IsNullOrEmpty(_sessionId))
                    throw new Exception("No se pudo iniciar sesión en SAP.");
            }

            return _sessionId;
        }
        public void CerrarSession()
        {
            if (!string.IsNullOrEmpty(_sessionId))
            {
                try
                {
                    _conexion.cl_logout(_login, _sessionId);
                    Console.WriteLine("🚪 Sesión SAP cerrada correctamente");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠ Error cerrando sesión SAP: {ex.Message}");
                }
                finally
                {
                    _sessionId = null;
                }
            }
        }

        public async Task ProcesarFacturaInternaAsync00(
    JObject factura,
    string session,
    int empresaInt)
        {
            string numAtCard = factura["NumAtCard"]?.ToString() ?? "SIN_NUM";

            string consecutivo =
    factura["DocumentLines"]?
        .First?["U_EXX_CONS"]?
        .ToString() ?? "";

            var arrayFactura = new JArray(factura);

            string respuesta = await _conexion.BusinessInvoiceBatch(
                _login,
                arrayFactura,
                session
            );

            if (string.IsNullOrWhiteSpace(respuesta))
                throw new Exception($"Respuesta SAP vacía ({numAtCard})");

            var result = BatchParser.ParseBatchResponse(respuesta);

            foreach (var ok in result.SuccessInvoices)
            {
                await _colaPagos.InsertarFacturaPendientePagoAsync(
                    ok.NumAtCard,
                    empresaInt,
                    factura["CardCode"]?.ToString(),
                    ok.DocTotal,
                    DateTime.Parse(factura["TaxDate"]?.ToString()),
                    factura["PaymentType"]?.ToString(),
                    int.Parse(ok.DocEntry),
                    factura["U_EXX_PV"]?.ToString(),
                    consecutivo
                );
              //  _ = _bpmysql.ActualizarEstadoInvoiceSqlAsync(consecutivo, 1, factura["U_EXX_PV"]?.ToString(), empresaInt, ok.DocEntry);


                Console.WriteLine($"🟢 Factura {ok.NumAtCard} encolada");
            }

            foreach (var err in result.ErrorMessages)
            {
                Console.WriteLine($"❌ SAP error {numAtCard}: {err}");
                await GmailHelper.SendBatchResponseViaGmailAsync($"❌ SAP error {numAtCard}: {err} : {arrayFactura.ToString()}");
            }
        }



        /// <summary>
        /// Procesa una factura individual: verifica si los ítems son BOM de venta,
        /// envía la factura al batch de SAP y encola los pagos pendientes.
        /// </summary>
        /// <param name="factura">Factura en formato JObject</param>
        /// <param name="session">ID de sesión SAP válido</param>
        /// <param name="empresaInt">1=ICG, 0=otra empresa</param>
        /// 

        /* codigo cambiado antes del 03072026*/
        //public async Task ProcesarFacturaInternaAsync(JObject factura, string session, int empresaInt)
        //{
        //    if (factura == null)
        //        throw new ArgumentNullException(nameof(factura));

        //    string numAtCard = factura["NumAtCard"]?.ToString() ?? "SIN_NUM";
        //    string consecutivo = factura["DocumentLines"]?.First?["U_EXX_CONS"]?.ToString() ?? "";

        //    // Creamos un array con la factura para enviarla al batch SAP
        //    var arrayFactura = new JArray(factura);

        //    // 🔹 Verificar si algún ítem es BOM de venta
        //    foreach (var line in factura["DocumentLines"])
        //    {
        //        string itemCode = line["ItemCode"]?.ToString();
        //        if (!string.IsNullOrWhiteSpace(itemCode))
        //        {
        //            bool esBOM = await EsBOMVentaAsync(itemCode,session); // método que valida BOM
        //            line["EsBOM"] = esBOM; // agregamos propiedad para referencia
        //            Console.WriteLine($"Item {itemCode} → EsBOM: {esBOM}");
        //        }
        //    }

        //    // 🔹 Enviar factura al batch de SAP
        //    string respuesta = await _conexion.BusinessInvoiceBatch(_login, arrayFactura, session);
        //    if (string.IsNullOrWhiteSpace(respuesta))
        //        throw new Exception($"Respuesta SAP vacía ({numAtCard})");

        //    // 🔹 Parsear respuesta del batch
        //    var result = BatchParser.ParseBatchResponse(respuesta);

        //    // 🔹 Insertar facturas exitosas en la cola de pagos
        //    foreach (var ok in result.SuccessInvoices)
        //    {
        //        await _colaPagos.InsertarFacturaPendientePagoAsync(
        //            ok.NumAtCard,
        //            empresaInt,
        //            factura["CardCode"]?.ToString(),
        //            ok.DocTotal,
        //            DateTime.Parse(factura["TaxDate"]?.ToString() ?? DateTime.Now.ToString()),
        //            factura["PaymentType"]?.ToString(),
        //            int.Parse(ok.DocEntry),
        //            factura["U_EXX_PV"]?.ToString(),
        //            consecutivo
        //        );

        //        Console.WriteLine($"🟢 Factura {ok.NumAtCard} encolada");
        //    }

        //    // 🔹 Reportar errores de SAP
        //    foreach (var err in result.ErrorMessages)
        //    {
        //        if (err.Contains("(160) El Establecimiento, Punto de Emision y Secuencial, ya se encuentra ingresado"))
        //        {
        //            Console.WriteLine($"❌ SAP error {numAtCard}: {err}");

        //            string ruta = @"C:\Desarrollo\archivo.txt";
        //            string texto = numAtCard ;

        //            // Agrega el texto sin borrar lo anterior
        //            File.AppendAllText(ruta, texto + Environment.NewLine);



        //        }
        //        else {
        //            string texto = "";
        //            string ruta = "";  
        //            if (empresaInt == 0)
        //            {
        //                ruta = ruta + @"C:\Desarrollo\zencillo_archivoinventario.txt";
        //                texto = numAtCard + "    " + err + "    " + arrayFactura;
        //            }
        //            else {
        //                ruta = ruta + @"C:\Desarrollo\ICG_archivoinventario.txt";
        //                texto =   numAtCard + "    " + err + "    " + arrayFactura;
        //            }


        //                // Agrega el texto sin borrar lo anterior
        //                File.AppendAllText(ruta, texto + Environment.NewLine);
        //            await GmailHelper.SendBatchResponseViaGmailAsync($"❌ SAP error {numAtCard}: {err} : {arrayFactura}");
        //        }



        //    }
        //}

        /* fin de codigo cambiado 03072026*/

        public async Task ProcesarFacturaInternaAsync(JObject factura, string session, int empresaInt)
        {
            if (factura == null)
                throw new ArgumentNullException(nameof(factura));

            string numAtCard = factura["NumAtCard"]?.ToString() ?? "SIN_NUM";
            string consecutivo = factura["DocumentLines"]?.First?["U_EXX_CONS"]?.ToString() ?? "";

            var arrayFactura = new JArray(factura);

            // Verificar BOM
            foreach (JObject line in factura["DocumentLines"])
            {
                string itemCode = line["ItemCode"]?.ToString();

                if (string.IsNullOrWhiteSpace(itemCode))
                    continue;

                bool esBOM = await EsBOMVentaAsync(itemCode, session);
                line["EsBOM"] = esBOM;

                Console.WriteLine($"Item {itemCode} → EsBOM: {esBOM}");
            }

            // Enviar a SAP
            string respuesta = await _conexion.BusinessInvoiceBatch(_login, arrayFactura, session);

            if (string.IsNullOrWhiteSpace(respuesta))
                throw new Exception($"Respuesta SAP vacía ({numAtCard})");

            var result = BatchParser.ParseBatchResponse(respuesta);

            // Facturas exitosas
            foreach (var ok in result.SuccessInvoices)
            {
                await _colaPagos.InsertarFacturaPendientePagoAsync(
                    ok.NumAtCard,
                    empresaInt,
                    factura["CardCode"]?.ToString(),
                    ok.DocTotal,
                    DateTime.Parse(factura["TaxDate"]?.ToString() ?? DateTime.Now.ToString()),
                    factura["PaymentType"]?.ToString(),
                    int.Parse(ok.DocEntry),
                    factura["U_EXX_PV"]?.ToString(),
                    consecutivo);

                Console.WriteLine($"🟢 Factura {ok.NumAtCard} encolada");
            }

            string rutaTxt = empresaInt == 0
                ? @"C:\Desarrollo\zencillo_archivoinventario.txt"
                : @"C:\Desarrollo\ICG_archivoinventario.txt";

            string rutaExcel = empresaInt == 0
                ? @"C:\Desarrollo\zencillo_archivoinventario.xlsx"
                : @"C:\Desarrollo\ICG_archivoinventario.xlsx";

            // Errores SAP
            foreach (string err in result.ErrorMessages)
            {
                Console.WriteLine($"❌ SAP error {numAtCard}: {err}");

                ExcelHelper.AgregarErrorExcel(rutaExcel, factura, err);

                if (err.Contains("(160) El Establecimiento, Punto de Emision y Secuencial, ya se encuentra ingresado"))
                {
                    File.AppendAllText(@"C:\Desarrollo\archivo.txt",
                        numAtCard + Environment.NewLine);

                    continue;
                }

                File.AppendAllText(
                    rutaTxt,
                    $"{numAtCard}    {err}    {arrayFactura}{Environment.NewLine}");

                await GmailHelper.SendBatchResponseViaGmailAsync(
                    $"❌ SAP error {numAtCard}: {err}\n\n{arrayFactura}");
            }
        }



        /// <summary>
        /// Valida si un ítem es BOM de venta consultando SAP B1 (Service Layer).
        /// </summary>
        /// <param name="itemCode">Código del ítem a validar</param>
        /// <returns>True si el ítem es BOM de venta, false en caso contrario</returns>
        public async Task<bool> EsBOMVentaAsync(string itemCode, string sessionId)
        {
            if (string.IsNullOrWhiteSpace(itemCode) || string.IsNullOrWhiteSpace(sessionId))
                return false;

            try
            {
                // 🔹 Service Layer: consulta BOM de venta
                string endpoint = $"roductTrees('{itemCode}')?$expand=BillOfMaterialsLines";

                var request = (HttpWebRequest)WebRequest.Create(_conexion.url + "/b1s/v1/" + endpoint);
                request.Method = "GET";
                request.ContentType = "application/json";
                request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
                request.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;

                using (var response = await request.GetResponseAsync())
                using (var stream = response.GetResponseStream())
                using (var reader = new StreamReader(stream))
                {
                    string json = await reader.ReadToEndAsync();
                    var obj = JObject.Parse(json);

                    var bomLines = obj["BillOfMaterialsLines"] as JArray;
                    return bomLines != null && bomLines.Count > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠ Error validando BOM del ítem {itemCode}: {ex.Message}");
                return false;
            }
        }


        /// <summary>
        /// Obtiene el detalle de un BOM de venta desde Service Layer
        /// </summary>
        /// <param name="itemCode">Código del ítem BOM</param>
        /// <param name="cantidad">Cantidad del ítem padre en la factura</param>
        /// <param name="sessionId">ID de sesión de Service Layer</param>
        /// <returns>JArray con las líneas del BOM</returns>
        public async Task<JArray> ObtenerDetalleBOMServiceLayerAsync(string itemCode, decimal cantidad, string sessionId)
        {
            JArray detalles = new JArray();

            if (string.IsNullOrWhiteSpace(itemCode) || string.IsNullOrWhiteSpace(sessionId))
                return detalles;

            try
            {
                // Endpoint Service Layer para BOM
                string endpoint = $"Items('{itemCode}')?$expand=BillOfMaterialsLines";

                var request = (HttpWebRequest)WebRequest.Create(_conexion.url + endpoint);
                request.Method = "GET";
                request.ContentType = "application/json";
                request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
                request.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;

                using (var response = await request.GetResponseAsync())
                using (var stream = response.GetResponseStream())
                using (var reader = new StreamReader(stream))
                {
                    string json = await reader.ReadToEndAsync();
                    var obj = JObject.Parse(json);

                    var bomLines = obj["BillOfMaterialsLines"] as JArray;
                    if (bomLines != null)
                    {
                        foreach (var line in bomLines)
                        {
                            // Multiplicar cantidad del componente por la cantidad del ítem padre
                            decimal cantidadLinea = line["Quantity"]?.Value<decimal>() ?? 0;
                            cantidadLinea *= cantidad;

                            JObject detalleLinea = new JObject
                            {
                                ["ItemCode"] = line["ItemCode"]?.ToString(),
                                ["Quantity"] = cantidadLinea,
                                ["Price"] = line["Price"]?.Value<decimal>() ?? 0,
                                ["LineTotal"] = (line["Price"]?.Value<decimal>() ?? 0) * cantidadLinea,
                                ["WarehouseCode"] = line["WarehouseCode"]?.ToString() ?? "DEFAULT",
                                ["VatGroup"] = line["VatGroup"]?.ToString() ?? "IVA0"
                            };

                            detalles.Add(detalleLinea);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠ Error obteniendo detalle BOM del ítem {itemCode}: {ex.Message}");
            }

            return detalles;
        }








        private async Task<string> ServiceLayerGetAsync(string endpoint, string sessionId)
        {
            string baseUrl = ConfigurationManager.AppSettings["ServiceLayerUrl"];

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("Cookie", $"B1SESSION={sessionId}");
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = await client.GetAsync(endpoint);
                if (!response.IsSuccessStatusCode)
                    throw new Exception($"Service Layer error: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");

                return await response.Content.ReadAsStringAsync();
            }
        }





        public async Task WorkerPagosAsync1(
    int empresa,
    CancellationToken cancellationToken)
        {
            const int MAX_PAGOS_CONCURRENTES = 2;
            const int LOTE = 10;

            var semaphore = new SemaphoreSlim(MAX_PAGOS_CONCURRENTES);

            while (!cancellationToken.IsCancellationRequested)
            {
                List<FacturaPendientePago> pendientes = null;
                string sessionId = null;

                try
                {
                    // 1️⃣ Obtener pendientes desde SQL (cola persistente)
                    pendientes = await _colaPagos.ObtenerPendientesAsync(empresa, LOTE);

                    if (pendientes == null || pendientes.Count == 0)
                    {
                        await Task.Delay(3000, cancellationToken);
                        continue;
                    }

                    // 2️⃣ Login SAP único para el lote
                    sessionId = _conexion.Cl_login(_login);
                    if (string.IsNullOrWhiteSpace(sessionId))
                    {
                        Console.WriteLine("❌ No se pudo iniciar sesión SAP (Pagos)");
                        await Task.Delay(5000, cancellationToken);
                        continue;
                    }

                    // 3️⃣ Configuración cacheada
                    var paymentConfigs = await _bpmysql.ObtenerPaymentConfigsSqlAsync();

                    var tareas = new List<Task>();

                    foreach (var f in pendientes)
                    {
                        await semaphore.WaitAsync(cancellationToken);

                        tareas.Add(Task.Run(async () =>
                        {
                            try
                            {
                                Console.WriteLine($"💰 Procesando pago factura {f.NumAtCard}");

                                await CrearPagoAsync_ParaleloSeguro(
                                    sessionId,
                                    paymentConfigs,
                                    f.CardCode,
                                    f.DocTotal,
                                    f.DocEntrySap,
                                    f.DocDate,
                                    f.PaymentType,
                                    f.Empresa
                                );

                                await _colaPagos.MarcarPagoProcesadoAsync(f.Id);
                                Console.WriteLine($"✅ Pago OK {f.NumAtCard}");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"❌ Error pago {f.NumAtCard}: {ex.Message}");
                                await _colaPagos.MarcarErrorAsync(f.Id, ex.Message);
                            }
                            finally
                            {
                                semaphore.Release();
                            }
                        }, cancellationToken));
                    }

                    await Task.WhenAll(tareas);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"🔥 Error WorkerPagosAsync: {ex.Message}");
                    await Task.Delay(5000, cancellationToken);
                }
                finally
                {
                    if (!string.IsNullOrWhiteSpace(sessionId))
                    {
                        _conexion.cl_logout(_login, sessionId);
                        Console.WriteLine("🚪 Sesión SAP pagos cerrada");
                    }
                }
            }

            semaphore.Dispose();
        }


        public async Task<ResultadoPagos> WorkerPagosAsync(
        int empresa,
        CancellationToken cancellationToken)
        {
            const int MAX_PAGOS_CONCURRENTES = 2;
            const int LOTE = 10;

            var semaphore = new SemaphoreSlim(MAX_PAGOS_CONCURRENTES);

            int procesados = 0;
            int errores = 0;

            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    List<FacturaPendientePago> pendientes;
                    string sessionId = null;

                    try
                    {
                        pendientes = await _colaPagos.ObtenerPendientesAsync(empresa, LOTE);

                        // 🔹 SIN PENDIENTES → TERMINA
                        if (pendientes == null || pendientes.Count == 0)
                            break;

                        sessionId = _conexion.Cl_login(_login);
                        if (string.IsNullOrWhiteSpace(sessionId))
                            throw new Exception("No se pudo iniciar sesión SAP");

                        var paymentConfigs =
                            await _bpmysql.ObtenerPaymentConfigsSqlAsync();

                        var tareas = pendientes.Select(async f =>
                        {
                            await semaphore.WaitAsync(cancellationToken);

                            try
                            {
                                await CrearPagoAsync_ParaleloSeguro(
                                    sessionId,
                                    paymentConfigs,
                                    f.CardCode,
                                    f.DocTotal,
                                    f.DocEntrySap,
                                    f.DocDate,
                                    f.PaymentType,
                                    f.Empresa);

                                await _colaPagos.MarcarPagoProcesadoAsync(f.Id);
                                Interlocked.Increment(ref procesados);
                            }
                            catch (Exception ex)
                            {
                                await _colaPagos.MarcarErrorAsync(f.Id, ex.Message);
                                Interlocked.Increment(ref errores);
                            }
                            finally
                            {
                                semaphore.Release();
                            }
                        }).ToList();

                        await Task.WhenAll(tareas);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"🔥 Error WorkerPagosAsync: {ex.Message}");
                        await Task.Delay(3000, cancellationToken);
                    }
                    finally
                    {
                        if (!string.IsNullOrWhiteSpace(sessionId))
                            _conexion.cl_logout(_login, sessionId);
                    }
                }
            }
            finally
            {
                semaphore.Dispose();
            }

            return new ResultadoPagos
            {
                Procesados = procesados,
                Errores = errores
            };
        }



        public class ResultadoPagos
        {
            public int Procesados { get; set; }
            public int Errores { get; set; }
        }



        public async Task EnviarRespuestaBatch(string respuestaBatch)
        {
            var adj = new EmailAttachment
            {
                FileName = "RespuestaBatch.json",
                Data = Encoding.UTF8.GetBytes(respuestaBatch),
                ContentType = "application",
                ContentSubtype = "json"
            };

            await EmailService.SendEmailAsync(
                to: ConfigurationManager.AppSettings["ToEmail"],
                subject: "Respuesta Batch SAP B1",
                body: "Se adjunta la respuesta generada por el batch de SAP B1.",
                attachments: new List<EmailAttachment> { adj }
            );
        }

        public async Task ProcesarFacturasPagosAsync(JArray facturas, string empresa)
        {
            try
            {
                if (facturas == null || facturas.Count == 0)
                {
                    Console.WriteLine("⚠️ No hay facturas para procesar.");
                    return;
                }

                // 1️⃣ Login SAP
                string sessionId = _conexion.Cl_login(_login);
                if (string.IsNullOrEmpty(sessionId))
                {
                    Console.WriteLine("❌ Error: No se pudo iniciar sesión en SAP.");
                    return;
                }

                // 2️⃣ Configuración de pagos desde MySQL (SP)
                List<PaymentConfig> paymentConfigs = _bpmysql.ObtenerPaymentConfigs();

                // 3️⃣ Enviar batch (facturas + pagos)
                string respuestaBatch = await _conexion.BusinessInvoiceWithPaymentsByType(_login, facturas,sessionId, paymentConfigs);

                //string respuestaBatch = await _conexion.BusinessInvoiceWithPaymentsBatchOptimized(_login, facturas, sessionId, paymentConfigs);
                //BusinessInvoiceWithPaymentsBatchOptimized


                if (string.IsNullOrEmpty(respuestaBatch))
                {
                    Console.WriteLine("⚠️ SAP devolvió una respuesta vacía.");
                    return;
                }

                // 4️⃣ Parsear respuesta
                var result = BatchParser.ParseBatchResponse(respuestaBatch);

               
                foreach (var code in result.SuccessInvoices)
                {
                    Console.WriteLine($"Factura OK -> {code.NumAtCard}");
             //       _ = _bpmysql.ActualizarEstadoInvoiceSqlAsync(code.NumAtCard, 1, Convert.ToInt32(empresa),code.DocEntry);
                }

                Console.WriteLine("❌ Errores:");
                foreach (var msg in result.ErrorMessages)
                {
                    string cardCode = BatchParser.ObtenerCardCodeError(msg);
                    Console.WriteLine($"Error en {cardCode}: {msg}");

                    await GmailHelper.SendBatchResponseViaGmailAsync(msg);
                }

                // 5️⃣ Logout
                _conexion.cl_logout(_login, sessionId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error en ProcesarFacturasPagosAsync: {ex.Message}");
            }
        }

        private void LogError(string message)
        {
            try
            {
                string logFile = @"C:\Logs\ServicioFacturas.log";
                string folder = Path.GetDirectoryName(logFile);

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                File.AppendAllText(logFile, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}{Environment.NewLine}");
            }
            catch { }
        }


        private async Task CrearPagoTarjetaAsync(string cardCode, decimal docTotal, string docEntry, DateTime docDate,string tipo)
        {

            var configs = _bpmysql.ObtenerPaymentConfigs();

            // Buscar la configuración correspondiente al tipo (por ejemplo, "EFECTIVO" o "CHEQUE")
            var config = configs.FirstOrDefault(c => c.TipoPago.Equals(tipo, StringComparison.OrdinalIgnoreCase));

            if (config == null)
            {
                Console.WriteLine($"❌ No se encontró configuración para el tipo de pago '{tipo}'.");
                return;
            }



            // Iniciar sesión
            string sessionId = _conexion.Cl_login(_login);
            if (string.IsNullOrEmpty(sessionId))
            {
                Console.WriteLine("❌ Error: No se pudo iniciar sesión en SAP.");
                return;
            }

        

            try
            {
                // Cabecera del pago
                Cl_orct cabecerapago = new Cl_orct
                {
                    CardCode = cardCode,
                    DocDate = DateTime.UtcNow,
                    CashAccount = "", // SAP requiere un string, puede dejarse vacío si es tarjeta
                    Series = config.Series,
                    TaxDate = docDate,
                    CashSum = 0
                };

                // Factura
                List<cl_PaymentInvoices> lstfacturas = new List<cl_PaymentInvoices>
        {
            new cl_PaymentInvoices
            {
                DocEntry = int.Parse(docEntry),
                AppliedSys = docTotal,
                SumApplied = docTotal
            }
        };

                // Datos de tarjeta de crédito
                List<CL_PaymentCreditCard> lstcreditcard = new List<CL_PaymentCreditCard>
        {
            new CL_PaymentCreditCard
            {
                CreditCard = config.CreditCardId,
                CreditAcct = config.CuentaContable,
                CreditCardNumber = cardCode,
                CardValidUntil = DateTime.Now.AddYears(2),
                VoucherNum = cardCode,
                CreditSum = docTotal,
                UTipoCompSRI = "18",
                UCxsNumVoucher = cardCode,
                UCxsAutVoucher = cardCode,
                UCxsNumLote = "L" + cardCode
            }
        };

                // Grabar pago
                string resultPago = await _conexion.GrabarPagoRecibidosCreditCard(_login, cabecerapago, lstfacturas, lstcreditcard, sessionId);
                Console.WriteLine("✅ Pago Tarjeta creado: " + resultPago);
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Error al crear pago tarjeta: " + ex.Message);
            }
            finally
            {
                // Cerrar sesión
                 _conexion.cl_logout(_login, sessionId);
                    
            }
        }

        private async Task CrearPagoEfectivoChequeAsync(string cardCode, decimal docTotal, string docEntry, DateTime docDate,string  tipo)
        {

            var configs =  _bpmysql.ObtenerPaymentConfigs();

            // Buscar la configuración correspondiente al tipo (por ejemplo, "EFECTIVO" o "CHEQUE")
            var config = configs.FirstOrDefault(c => c.TipoPago.Equals(tipo, StringComparison.OrdinalIgnoreCase));

            if (config == null)
            {
                Console.WriteLine($"❌ No se encontró configuración para el tipo de pago '{tipo}'.");
                return;
            }



            // Iniciar sesión de forma asincrónica
            string sessionId = _conexion.Cl_login(_login);
            if (string.IsNullOrEmpty(sessionId))
            {
                Console.WriteLine("❌ Error: No se pudo iniciar sesión en SAP.");
                return;
            }

            try
            {
                // Cabecera del pago
                Cl_orct cabecerapago = new Cl_orct
                {
                    CardCode = cardCode,
                    DocDate = DateTime.UtcNow,
                    CashAccount = config.CuentaContable, // Cuenta de efectivo o cheque
                    Series = config.Series,
                    TaxDate = docDate,
                    CashSum = docTotal
                };

                // Factura
                List<cl_PaymentInvoices> lstfacturas = new List<cl_PaymentInvoices>
        {
            new cl_PaymentInvoices
            {
                DocEntry = int.Parse(docEntry),
                AppliedSys = docTotal,
                SumApplied = docTotal
            }
        };

                // Grabar pago
                string resultPago = await _conexion.GrabarPagoRecibidos(_login, cabecerapago, lstfacturas, sessionId);
                Console.WriteLine("✅ Pago Efectivo/Cheque creado: " + resultPago);
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Error al crear pago efectivo/cheque: " + ex.Message);
            }
            finally
            {
                // Cerrar sesión siempre
                _conexion.cl_logout(_login, sessionId);
            }
        }


        public async Task<List<FormaPago>> ObtenerFormasPagoAsync(long? docEntry = null, int? empresa = null)
        {
            var lista = new List<FormaPago>();

            try
            {
                using (SqlConnection con = new SqlConnection(connectionStringSql))
                using (SqlCommand cmd = new SqlCommand("sp_obtener_formas_pago", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@docentry", (object)docEntry ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@empresa", (object)empresa ?? DBNull.Value);

                    await con.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            try
                            {
                                // Siempre convierte a string, venga INT, BIGINT, VARCHAR, etc.
                                string idFacturaRaw = reader["idfactura"]?.ToString().Trim();

                                var item = new FormaPago
                                {
                                    Id = reader.SafeGetInt64("id"),

                                    // Si viene "-" lo dejamos vacío
                                    IdFactura = (idFacturaRaw == "-" ? "" : idFacturaRaw),

                                    Serie = reader.SafeGetString("serie"),
                                    IdFormaPago = reader.SafeGetInt32("idformapago"),
                                    FormaPagoNombre = reader.SafeGetString("formapago"),
                                    CodFormaPago = reader.SafeGetInt32("codformapago"),
                                    RedValorTotal = reader.SafeGetDecimal("redvalortotal"),
                                    ValorFormaPago = reader.SafeGetDecimal("valorformapago"),

                                    // Si viene "-" → 0
                                    ValorRecibido = reader["valorrecibido"]?.ToString() == "-"
                                                    ? 0
                                                    : reader.SafeGetDecimal("valorrecibido"),

                                    Empresa = reader.SafeGetInt32("empresa")
                                };

                                lista.Add(item);
                            }
                            catch (Exception exRow)
                            {
                                LogError($"⚠ Error procesando una fila del SP: {exRow.Message}");
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                LogError($"❌ Error SQL en ObtenerFormasPagoAsync: {sqlEx.Message}");
                throw;
            }
            catch (Exception ex)
            {
                LogError($"❌ Error general en ObtenerFormasPagoAsync: {ex.Message}");
                throw;
            }

            return lista;
        }


        public async Task CrearPagoAsync_ParaleloSeguro(
    string sessionId,
    List<PaymentConfig> paymentConfigs,
    string cardCode,
    decimal docTotal,
    int docEntry,
    DateTime docDate,
    string tipoPago,
    int empresa)
        {



            if (string.IsNullOrWhiteSpace(sessionId))
                throw new Exception("SessionId inválido");

            if (string.IsNullOrWhiteSpace(cardCode) || docEntry <= 0)
                throw new Exception("Datos de factura inválidos");

            // 1️⃣ Obtener formas de pago (SQL → conexión local)
            List<FormaPago> formasPago = await ObtenerFormasPagoAsync(docEntry, empresa);
            if (!formasPago.Any())
                throw new Exception("No existen formas de pago");

            // 2️⃣ Cabecera pago SAP
            var cabecerapago = new Cl_orct
            {
                CardCode = cardCode,
                DocDate = DateTime.UtcNow,
                TaxDate = docDate
            };

            var lstfacturas = new List<cl_PaymentInvoices>
    {
        new cl_PaymentInvoices
        {
            DocEntry = docEntry,
            AppliedSys = docTotal,
            SumApplied = docTotal
        }
    };

            var lstcreditcard = new List<CL_PaymentCreditCard>();

            // 3️⃣ Procesar formas de pago (función pura)
            ProcesarFormasPago(
                formasPago,
                paymentConfigs,
                cabecerapago,
                lstcreditcard,
                tipoPago,
                docTotal
            );

            // 4️⃣ Enviar pago a SAP (usa sesión compartida, NO login)
            string idPagoSap = await _conexion.GrabarPagoRecibidosCreditCard(
                _login,
                cabecerapago,
                lstfacturas,
                lstcreditcard,
                sessionId
            );

            // 5️⃣ Actualizar SQL (idempotente)
            await ActualizarPagoSapAsync(docEntry, empresa, idPagoSap);
        }


        private async Task ActualizarPagoSapAsync(
    int docEntry,
    int empresa,
    string idPagoSap)
        {
            if (docEntry <= 0)
                throw new ArgumentException("docEntry inválido");

            if (string.IsNullOrWhiteSpace(idPagoSap))
                throw new ArgumentException("idPagoSap inválido");

            using (SqlConnection con = new SqlConnection(connectionStringSql))
            using (SqlCommand cmd = new SqlCommand("sp_actualizar_pago_sap", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@docentry", SqlDbType.BigInt).Value = docEntry;
                cmd.Parameters.Add("@empresa", SqlDbType.Int).Value = empresa;
                cmd.Parameters.Add("@idpago", SqlDbType.VarChar, 50).Value = idPagoSap;

                await con.OpenAsync().ConfigureAwait(false);
                await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
            }
        }



        private void ProcesarFormasPago(
    List<FormaPago> formasPago,
    List<PaymentConfig> paymentConfigs,
    Cl_orct cabecerapago,
    List<CL_PaymentCreditCard> lstcreditcard,
    string tipoPago,
    decimal docTotal)
        {
            if (formasPago == null || !formasPago.Any())
                throw new Exception("No existen formas de pago");

            if (paymentConfigs == null || !paymentConfigs.Any())
                throw new Exception("No existe configuración de pagos");

            decimal totalAsignado = 0;

            foreach (var p in formasPago)
            {
                var config = paymentConfigs.FirstOrDefault(c =>
                    c.TipoPago.Equals(p.FormaPagoNombre, StringComparison.OrdinalIgnoreCase));

                if (config == null)
                    continue;

                if (cabecerapago.Series == 0)
                    cabecerapago.Series = config.Series;

                decimal monto = p.ValorFormaPago > 0
                    ? p.ValorFormaPago
                    : p.ValorRecibido > 0
                        ? p.ValorRecibido
                        : 0;

                if (monto <= 0)
                    continue;

                totalAsignado += monto;

              

                if (config.TipoPago.ToUpperInvariant().Contains("TARJETA"))
                {
                    lstcreditcard.Add(new CL_PaymentCreditCard
                    {
                        CreditCard = config.CreditCardId,
                        CreditAcct = config.CuentaContable,
                        CreditCardNumber = cabecerapago.CardCode,
                        CardValidUntil = DateTime.Now.AddYears(2),
                        VoucherNum = cabecerapago.CardCode,
                        CreditSum = monto,
                        UTipoCompSRI = "18",
                        UCxsNumVoucher = cabecerapago.CardCode,
                        UCxsAutVoucher = cabecerapago.CardCode,
                        UCxsNumLote = "L" + cabecerapago.CardCode
                    });
                }
                else {

                    if (!string.Equals(config.TipoPago, "TARJETA", StringComparison.OrdinalIgnoreCase))
                    {
                        switch (config.TipoPago.ToUpperInvariant())
                        {
                            case "EFECTIVO":
                            case "CHEQUE":
                                cabecerapago.CashAccount = config.CuentaContable;
                                cabecerapago.CashSum += monto;
                                break;

                            case "RAPPI":
                                cabecerapago.CashAccount = "_SYS00000009140";
                                cabecerapago.CashSum += monto;
                                break;
                            default:
                                cabecerapago.CashAccount = config.CuentaContable;
                                cabecerapago.CashSum += monto;
                                break;

                        }
                    }
                }
            
            
            
            
            
            
            }

            if (totalAsignado <= 0)
                throw new Exception("No se pudo asignar ningún monto");

            if (totalAsignado > docTotal)
                throw new Exception("El pago excede el total del documento");
        }



       





        public async Task ProcesarNotaCreditoAsync(JObject cabecera, string empresa, int idnotacredito)
        {
            string sessionId = _conexion.Cl_login(_login);

            if (string.IsNullOrEmpty(sessionId))
            {
                Console.WriteLine("❌ Error: No se pudo iniciar sesión en SAP.");
                return;
            }

            try
            {
                // 1️⃣ Grabar la nota de crédito en SAP
                string docEntry = await _conexion.GrabarNotaCreditoAsync(cabecera, sessionId);

                if (docEntry != "0")
                {
                    Console.WriteLine($"✅ Nota de Crédito registrada en SAP con DocEntry {docEntry}");

                    // 2️⃣ Actualizar estado en MySQL (opcional)
                    string numAtCard = cabecera["NumAtCard"]?.ToString();
                    if (!string.IsNullOrEmpty(numAtCard))
                    {
                        await _bpmysql.ActualizarNCSqlAsync(numAtCard, 1);
                        Console.WriteLine($"📌 Estado de NC actualizado en MySQL para NumAtCard {numAtCard}");
                    }
                }
                else
                {

                    await GmailHelper.SendBatchResponseViaGmailAsync($" No se pudo actualizar la NC { cabecera.ToString()}");
                    Console.WriteLine("❌ No se pudo registrar la nota de crédito en SAP.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error en ProcesarNotaCreditoAsync: {ex.Message}");
            }
            finally
            {
                // 3️⃣ Logout siempre
                _conexion.cl_logout(_login, sessionId);
            }
        }

        

        public async Task<string> GrabarOrdenVentaAsync(
    JObject cabecera,
    IProgress<ProgresoProceso> progress = null)
        {
            string sessionId = null;

            try
            {
                progress?.Report(new ProgresoProceso
                {
                    Porcentaje = 10,
                    Mensaje = "Iniciando sesión en SAP..."
                });

                sessionId = _conexion.Cl_login(_login);

                if (string.IsNullOrEmpty(sessionId))
                    throw new Exception("No se pudo iniciar sesión en SAP");

                progress?.Report(new ProgresoProceso
                {
                    Porcentaje = 40,
                    Mensaje = "Grabando Orden de Venta en SAP..."
                });

                var docEntry = await _conexion.GrabarOrdendeVentaSapAsync(cabecera, sessionId);

                if (string.IsNullOrEmpty(docEntry) || docEntry == "0")
                    throw new Exception("SAP no devolvió DocEntry");

                progress?.Report(new ProgresoProceso
                {
                    Porcentaje = 70,
                    Mensaje = "Actualizando estado en MySQL..."
                });

                var numAtCard = cabecera["NumAtCard"]?.ToString();
                if (!string.IsNullOrEmpty(numAtCard))
                {
                    await _bpmysql.MarcarOrdendeVentaProcesadaSqlAsync(numAtCard, 1, docEntry);
                }

                progress?.Report(new ProgresoProceso
                {
                    Porcentaje = 100,
                    Mensaje = "Proceso finalizado correctamente"
                });

                return docEntry;
            }
            catch (Exception ex)
            {
                progress?.Report(new ProgresoProceso
                {
                    Porcentaje = 0,
                    Mensaje = "Error: " + ex.Message
                });

               
                return "0";
            }
            finally
            {
                if (!string.IsNullOrEmpty(sessionId))
                    _conexion.cl_logout(_login, sessionId);
            }
        }









    }
    public static class DataReaderExtensions
    {
        public static string SafeGetString(this SqlDataReader reader, string col)
        {
            int idx = reader.GetOrdinal(col);
            return reader.IsDBNull(idx) ? string.Empty : reader.GetString(idx);
        }

        public static int SafeGetInt32(this SqlDataReader reader, string col)
        {
            int idx = reader.GetOrdinal(col);
            return reader.IsDBNull(idx) ? 0 : reader.GetInt32(idx);
        }

        public static long SafeGetInt64(this SqlDataReader reader, string col)
        {
            int idx = reader.GetOrdinal(col);
            return reader.IsDBNull(idx) ? 0 : reader.GetInt64(idx);
        }

        public static decimal SafeGetDecimal(this SqlDataReader reader, string col)
        {
            int idx = reader.GetOrdinal(col);
            return reader.IsDBNull(idx) ? 0 : reader.GetDecimal(idx);
        }
    }
    public class ProgresoProceso
    {
        public int Porcentaje { get; set; }
        public string Mensaje { get; set; } = string.Empty;
    }


 







    }
