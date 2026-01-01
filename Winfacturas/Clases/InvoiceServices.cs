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

        public InvoiceServices(Login_ login)
        {
        //    _login = login;
        //    _conexion = new cl_login();
        //    _bpmysql = new clmysqlBusinessInvoices();
        //    _colaPagos = new ColaPagosRepository(
        //ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString
        //);
            _login = login ?? throw new ArgumentNullException(nameof(login));
            _conexion = new cl_login();
            _bpmysql = new clmysqlBusinessInvoices();

            _connectionStringSql =
                ConfigurationManager.AppSettings["connectionStringsql"]
                ?? throw new Exception(
                    "Falta la clave 'connectionStringsql' en App.config");

            _colaPagos = new ColaPagosRepository(_connectionStringSql);



    
        }

        /// <summary>
        /// Procesa facturas en batch hacia SAP B1 Service Layer
        /// </summary>
        /// <param name="facturas">Arreglo JSON con facturas (Newtonsoft JArray)</param>
        /*proceso todo en bathc
         public async Task ProcesarFacturasAsync(JArray facturas, string empresa)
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
            
                // 2️⃣ Enviar batch
                string respuestaBatch = await _conexion.BusinessInvoiceBatch(_login, facturas, sessionId);

                if (string.IsNullOrEmpty(respuestaBatch))
                {
                    Console.WriteLine("⚠️ SAP devolvió una respuesta vacía.");
                    return;
                }

                // 3️⃣ Parsear respuesta
                var result = BatchParser.ParseBatchResponse(respuestaBatch);

                Console.WriteLine("✅ Éxitos:");
                foreach (var code in result.SuccessInvoices)
                {
                    Console.WriteLine($"Factura OK -> {code}");
                    // Ejemplo si quieres actualizar en MySQL:
                    _ = _bpmysql.ActualizarEstadoInvoiceSqlAsync(code.NumAtCard, 1, Convert.ToInt32(empresa),code.DocEntry);
                   
                    JObject facturaEncontrada = facturas
                        .Children<JObject>()
                        .FirstOrDefault(f => f["NumAtCard"]?.ToString() == code.NumAtCard);

                    if (facturaEncontrada != null)
                    {
                        decimal docTotal = facturaEncontrada["DocTotal"]?.Value<decimal>() ?? 0;
                        string cardCode = facturaEncontrada["CardCode"]?.ToString();
                        string paymentType = facturaEncontrada["PaymentType"]?.ToString();

                        Console.WriteLine($"NumAtCard: {code.NumAtCard}");
                        Console.WriteLine($"DocTotal: {docTotal}");
                        Console.WriteLine($"CardCode: {cardCode}");
                        Console.WriteLine($"PaymentType: {paymentType}");

                        string docDateStr = facturaEncontrada["DocDate"]?.ToString();
                        DateTime docDate = DateTime.MinValue;

                        if (!DateTime.TryParseExact(docDateStr, "d/M/yyyy H:mm:ss",
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out docDate))
                        {
                            // Intentar parse general por si no coincide el formato exacto
                            DateTime.TryParse(docDateStr, out docDate);
                        }


                        if (paymentType == "Efectivo" || paymentType == "Cheque" || paymentType == "Rappi")
                        {
                           // _ = CrearPagoEfectivoChequeAsync(cardCode, docTotal, code.DocEntry, docDate, paymentType);
                            _ = CrearPagoAsync(cardCode, docTotal, code.DocEntry, docDate, paymentType);
                            
                        }
                        else
                        {
                          // _ = CrearPagoTarjetaAsync(cardCode, docTotal, code.DocEntry, docDate, paymentType);
                            _ = CrearPagoAsync(cardCode, docTotal, code.DocEntry, docDate, paymentType);
                        }


                       
                    }
                    else
                    {
                        Console.WriteLine("Factura no encontrada.");
                    }


                    

                }


                Console.WriteLine("❌ Errores:");
                foreach (var msg in result.ErrorMessages)
                {
                    string cardCode = BatchParser.ObtenerCardCodeError(msg);

                    await GmailHelper.SendBatchResponseViaGmailAsync(facturas.ToString());

                }

                // 4️⃣ Logout
                _conexion.cl_logout(_login, sessionId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error en ProcesarFacturasAsync: {ex.Message}");
            }
        }

        */


        /*    public async Task ProcesarFacturasAsync(JArray facturas, string empresa)
            {
                if (facturas == null || facturas.Count == 0)
                {
                    Console.WriteLine("⚠️ No hay facturas para procesar.");
                    return;
                }

                string sessionId = null;
                var tareas = new List<Task>();
                var semaphore = new SemaphoreSlim(5); // ⚙️ Máximo 5 tareas simultáneas

                try
                {
                    // 1️⃣ Login a SAP
                    sessionId = _conexion.Cl_login(_login);
                    if (string.IsNullOrEmpty(sessionId))
                    {
                        Console.WriteLine("❌ Error: No se pudo iniciar sesión en SAP.");
                        return;
                    }

                    // 2️⃣ Recorrer facturas y crear una tarea por cada una
                    for (int i = 0; i < facturas.Count; i++)
                    {
                        var factura = (JObject)facturas[i];
                        await semaphore.WaitAsync(); // Esperar turno para no exceder el límite

                        tareas.Add(Task.Run(async () =>
                        {
                            try
                            {
                                string numAtCard = factura["NumAtCard"]?.ToString() ?? "SIN_NUM";
                                string idfactura = factura["idfacura"]?.ToString() ?? "0";
                                string serie = factura["serie"]?.ToString() ?? "";

                                Console.WriteLine($"📦 Enviando factura {numAtCard}...");

                                // Enviar UNA sola factura como batch individual
                                var arrayFactura = new JArray(factura);
                                string respuesta = await _conexion.BusinessInvoiceBatch(_login, arrayFactura, sessionId);
                                await Task.Delay(1000); // Pausa de 2 segundos entre correos
                                if (string.IsNullOrEmpty(respuesta))
                                {
                                    Console.WriteLine($"⚠️ SAP devolvió una respuesta vacía para {numAtCard}.");
                                    return;
                                }

                                // Parsear respuesta SAP
                                var result = BatchParser.ParseBatchResponse(respuesta);

                                // ✅ Éxitos
                                foreach (var code in result.SuccessInvoices)
                                {   decimal resultado =  code.DocTotal ;
                                    string DocEntrystr = code.DocEntry;

                                    int empresaInt = 0;

                                    if (empresa != "ZENCILLO")
                                    {
                                        empresaInt = 1;
                                    }


                                    await _bpmysql.ActualizarEstadoInvoiceSqlAsync(
                                        code.NumAtCard, 1, empresaInt, code.DocEntry);


                                    string cardCode = factura["CardCode"]?.ToString();
                                    string paymentType = factura["PaymentType"]?.ToString();
                                    DateTime.TryParse(factura["TaxDate"]?.ToString(), out var docDate);

                                    string docEntryStr = code.DocEntry;
                                    int DocEntry;

                                    if (!int.TryParse(docEntryStr, out DocEntry))
                                    {
                                        Console.WriteLine($"❌ Valor inválido para DocEntry: {docEntryStr}");
                                        return;
                                    }

                                  //  await CrearPagoAsync_ParaleloSeguro(cardCode, resultado, DocEntry, docDate, paymentType, empresaInt);
                                    await Task.Delay(50);
                                }

                                // ❌ Errores
                                foreach (var msg in result.ErrorMessages)
                                {
                                    string mensajeerror = $"❌ Error en factura {numAtCard}: {msg}";
                                    //  Console.WriteLine($"❌ Error en factura {numAtCard}: {msg}");
                                      await GmailHelper.SendBatchResponseViaGmailAsync(mensajeerror + factura.ToString());

                                    _ = EnviarRespuestaBatch(mensajeerror + factura.ToString());
                                    await Task.Delay(2000); // Pausa de 2 segundos entre correos

                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"❌ Error procesando factura: {ex.Message}");
                            }
                            finally
                            {
                                semaphore.Release(); // Liberar el turno
                            }
                        }));
                    }

                    // 3️⃣ Esperar que todas las tareas terminen
                    await Task.WhenAll(tareas);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error general en ProcesarFacturasAsync: {ex.Message}");
                }
                finally
                {
                    // 4️⃣ Logout de SAP garantizado
                    if (!string.IsNullOrEmpty(sessionId))
                    {
                        Console.WriteLine("🚪 Cerrando sesión en SAP...");
                        _conexion.cl_logout(_login, sessionId);
                    }

                    semaphore.Dispose();
                }
            }
        */

        /*
        public async Task ProcesarFacturasAsync(JArray facturas, string empresa)
        {
            if (facturas == null || facturas.Count == 0)
            {
                Console.WriteLine("⚠️ No hay facturas para procesar.");
                return;
            }

            const int MAX_FACTURAS = 2;
            var semaphore = new SemaphoreSlim(MAX_FACTURAS);
            var tareas = new List<Task>();

            string sessionFactura = null;

            try
            {
                sessionFactura = _conexion.Cl_login(_login);
                if (string.IsNullOrEmpty(sessionFactura))
                {
                    Console.WriteLine("❌ No se pudo iniciar sesión en SAP.");
                    return;
                }

                foreach (JObject factura in facturas)
                {
                    await semaphore.WaitAsync();

                    tareas.Add(Task.Run(async () =>
                    {
                        try
                        {
                            string numAtCard = factura["NumAtCard"]?.ToString() ?? "SIN_NUM";
                            string U_EXX_PV = factura["U_EXX_PV"]?.ToString() ?? "";
                            string consecutivo =
    factura["DocumentLines"]?
        .First?["U_EXX_CONS"]?
        .ToString() ?? string.Empty;



                            

                            Console.WriteLine($"📄 Procesando factura {numAtCard}");

                            var arrayFactura = new JArray(factura);
                            string respuesta = await _conexion.BusinessInvoiceBatch(
                                _login,
                                arrayFactura,
                                sessionFactura
                            );

                            if (string.IsNullOrWhiteSpace(respuesta))
                            {
                                Console.WriteLine($"⚠️ Respuesta vacía para {numAtCard}");
                                return;
                            }

                            int empresaInt = empresa == "ICG" ? 1 : 0;
                            var result = BatchParser.ParseBatchResponse(respuesta);

                            // ✅ FACTURAS OK → INSERTAR EN COLA SQL
                            foreach (var ok in result.SuccessInvoices)
                            {
                                await _colaPagos.InsertarFacturaPendientePagoAsync(
                                    ok.NumAtCard,
                                    int.Parse(ok.DocEntry),
                                    factura["CardCode"]?.ToString(),
                                    ok.DocTotal,
                                    DateTime.Parse(factura["TaxDate"]?.ToString()),
                                    factura["PaymentType"]?.ToString(),
                                    empresaInt,
                                    U_EXX_PV
                                );

                               
                                    _ = _bpmysql.ActualizarEstadoInvoiceSqlAsync(consecutivo, 1, U_EXX_PV, empresaInt, ok.DocEntry);
                                      Console.WriteLine($"🟢 Factura {ok.NumAtCard} encolada para pago");
                            }

                            // ❌ ERRORES SAP
                            foreach (var err in result.ErrorMessages)
                            {
                                string mensaje = $"❌ Error factura {numAtCard}: {err}";
                                Console.WriteLine(mensaje);

                                await GmailHelper.SendBatchResponseViaGmailAsync(
                                    mensaje + Environment.NewLine + factura.ToString()
                                );
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"❌ Error procesando factura: {ex.Message}");
                        }
                        finally
                        {
                            semaphore.Release();
                        }
                    }));
                }

                await Task.WhenAll(tareas);
            }
            finally
            {
                if (!string.IsNullOrEmpty(sessionFactura))
                {
                    _conexion.cl_logout(_login, sessionFactura);
                    Console.WriteLine("🚪 Sesión SAP cerrada");
                }

                semaphore.Dispose();
            }
        }
        */

        /*
        public async Task ProcesarFacturasAsync(
    JObject factura,
    int empresaInt,
    SemaphoreSlim semaphore)
        {
            await semaphore.WaitAsync();

            string session = null;

            try
            {
                session = _conexion.Cl_login(_login);
                if (string.IsNullOrEmpty(session))
                    throw new Exception("No se pudo iniciar sesión SAP");

                var arrayFactura = new JArray(factura);

                string respuesta = await _conexion.BusinessInvoiceBatch(
                    _login,
                    arrayFactura,
                    session
                );

                if (string.IsNullOrWhiteSpace(respuesta))
                    throw new Exception("Respuesta SAP vacía");

                var result = BatchParser.ParseBatchResponse(respuesta);

                foreach (var ok in result.SuccessInvoices)
                {
                    await _colaPagos.InsertarFacturaPendientePagoAsync(
                        ok.NumAtCard,
                        int.Parse(ok.DocEntry),
                        factura["CardCode"]?.ToString(),
                        ok.DocTotal,
                        DateTime.Now,
                        factura["PaymentType"]?.ToString(),
                        empresaInt,
                        factura["U_EXX_PV"]?.ToString()
                    );
                }
            }
            finally
            {
                if (!string.IsNullOrEmpty(session))
                    _conexion.cl_logout(_login, session);

                semaphore.Release();
            }
        }

        */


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


        public async Task ProcesarFacturaInternaAsync(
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





        /*
        private void CrearPagoEfectivoCheque(string cardCode, decimal docTotal, string docEntry, DateTime docDate)
        {
            string sessionId = _conexion.Cl_login(_login);
            if (string.IsNullOrEmpty(sessionId))
            {
                Console.WriteLine("❌ Error: No se pudo iniciar sesión en SAP.");
                return;
            }

            Cl_orct cabecerapago = new Cl_orct
            {
                CardCode = cardCode,
                DocDate = DateTime.UtcNow,
                CashAccount = "_SYS00000009087",
                Series = 21,
                TaxDate = docDate,
                CashSum = docTotal
            };

            List<cl_PaymentInvoices> lstfacturas = new List<cl_PaymentInvoices>
    {
        new cl_PaymentInvoices
        {
            DocEntry = int.Parse(docEntry),
            AppliedSys = docTotal,
            SumApplied = docTotal
        }
    };
            
            string resultPago = await _conexion.GrabarPagoRecibidos(_login,  cabecerapago, lstfacturas,sessionId);
            Console.WriteLine("Pago Efectivo/Cheque creado: " + resultPago);
        }

        private void CrearPagoTarjeta(string cardCode, decimal docTotal, string docEntry, DateTime docDate)
        {

            string sessionId = _conexion.Cl_login(_login);
            if (string.IsNullOrEmpty(sessionId))
            {
                Console.WriteLine("❌ Error: No se pudo iniciar sesión en SAP.");
                return;
            }

            Cl_orct cabecerapago = new Cl_orct
            {
                CardCode = cardCode,
                DocDate = DateTime.UtcNow,
                CashAccount = null,
                Series = 21,
                TaxDate = docDate,
                CashSum = 0
            };

            List<cl_PaymentInvoices> lstfacturas = new List<cl_PaymentInvoices>
    {
        new cl_PaymentInvoices
        {
            DocEntry = int.Parse(docEntry),
            AppliedSys = docTotal,
            SumApplied = docTotal
        }
    };

            List<CL_PaymentCreditCard> lstcreditcard = new List<CL_PaymentCreditCard>
    {
        new CL_PaymentCreditCard
        {
            CreditCard = 4,
            CreditAcct = "_SYS00000009123",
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

            string resultPago = await _conexion.GrabarPagoRecibidosCreditCard(_login, cabecerapago, lstfacturas, lstcreditcard, sessionId);
            Console.WriteLine("Pago Tarjeta creado: " + resultPago);
        }

        */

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




        //public async Task<List<FormaPago>> ObtenerFormasPagoAsync(long? docEntry = null, int? empresa = null)
        //{
        //    var lista = new List<FormaPago>();

        //    using (SqlConnection con = new SqlConnection(connectionStringSql))
        //    using (SqlCommand cmd = new SqlCommand("sp_obtener_formas_pago", con))
        //    {
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@docentry", (object)docEntry ?? DBNull.Value);
        //        cmd.Parameters.AddWithValue("@empresa", (object)empresa ?? DBNull.Value);

        //        await con.OpenAsync();

        //        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
        //        {
        //            while (await reader.ReadAsync())
        //            {
        //                var item = new FormaPago
        //                {

        //                    Id = reader.GetInt64(reader.GetOrdinal("id")),

        //                    IdFactura = reader.GetInt64(reader.GetOrdinal("idfactura")),
        //                    Serie = reader["serie"].ToString(),
        //                    IdFormaPago = reader.GetInt32(reader.GetOrdinal("idformapago")),
        //                    FormaPagoNombre = reader["formapago"].ToString(),
        //                    CodFormaPago = reader.GetInt32(reader.GetOrdinal("codformapago")),
        //                    RedValorTotal = reader.GetDecimal(reader.GetOrdinal("redvalortotal")),
        //                    ValorFormaPago = reader.GetDecimal(reader.GetOrdinal("valorformapago")),
        //                    ValorRecibido = reader.GetDecimal(reader.GetOrdinal("varlorrecibido")), // cambia si corregiste el nombre
        //                    Empresa = reader.GetInt32(reader.GetOrdinal("empresa"))
        //                };
        //                lista.Add(item);
        //            }
        //        }
        //    }

        //    return lista;
        //}

        //   private async Task CrearPagoAsync2(
        //string cardCode,
        //decimal docTotal,
        //long docEntry,
        //DateTime docDate,
        //string tipoPago)  // "Tarjeta", "Efectivo" o "Cheque"
        //   {
        //       if (string.IsNullOrWhiteSpace(cardCode) || docEntry>0)
        //       {
        //           Console.WriteLine("❌ Error: Parámetros inválidos (cardCode o docEntry vacíos).");
        //           return;
        //       }


        //       // Obtener configuraciones de pago
        //       var configs = await _bpmysql.
        //       ();
        //       var config = configs.FirstOrDefault(c => c.TipoPago.Equals(tipoPago, StringComparison.OrdinalIgnoreCase));

        //       if (config == null)
        //       {
        //           Console.WriteLine($"❌ No se encontró configuración para el tipo de pago '{tipoPago}'.");
        //           return;
        //       }

        //       // Iniciar sesión SAP
        //       string sessionId = _conexion.Cl_login(_login);
        //       if (string.IsNullOrEmpty(sessionId))
        //       {
        //           Console.WriteLine("❌ Error: No se pudo iniciar sesión en SAP.");
        //           return;
        //       }

        //       try
        //       {


        //           // Cabecera del pago
        //           Cl_orct cabecerapago = new Cl_orct
        //           {
        //               CardCode = cardCode,
        //               DocDate = DateTime.UtcNow,
        //               Series = config.Series,
        //               TaxDate = docDate,

        //           };



        //           // Factura
        //           var lstfacturas = new List<cl_PaymentInvoices>
        //               {
        //                   new cl_PaymentInvoices
        //                   {
        //                       DocEntry = docEntry,
        //                       AppliedSys = docTotal,
        //                       SumApplied = docTotal
        //                   }
        //               };

        //           var formasPago = await ObtenerFormasPagoAsync(docEntry: docEntry, empresa: 0);

        //           // Ejemplo: mostrar en consola
        //           foreach (var p in formasPago)
        //           {

        //               var config1 = configs.FirstOrDefault(c => c.TipoPago.Equals(p.FormaPagoNombre, StringComparison.OrdinalIgnoreCase));

        //               switch (tipoPago.ToUpper())
        //               {
        //                   case "EFECTIVO":
        //                       cabecerapago.CashAccount = config.CuentaContable; // cuenta contable de caja
        //                       cabecerapago.CashSum = docTotal;
        //                       break;

        //                   case "CHEQUE":
        //                       cabecerapago.CashAccount = config.CuentaContable; // cuenta contable de caja
        //                       cabecerapago.CashSum = docTotal;
        //                       break;

        //                   case "RAPPI":
        //                       cabecerapago.CashAccount = config.CuentaContable; // cuenta contable de caja
        //                       cabecerapago.CashSum = docTotal;
        //                       break;

        //                   default:
        //                       cabecerapago.CashAccount = ""; // cuenta contable de caja
        //                       cabecerapago.CashSum = 0;
        //                       break;
        //               }

        //               if (!string.IsNullOrEmpty(tipoPago) && tipoPago.IndexOf("tarjeta", StringComparison.OrdinalIgnoreCase) >= 0)
        //               {
        //                   // Datos de tarjeta de crédito
        //                   var lstcreditcard = new List<CL_PaymentCreditCard>
        //                   {
        //                       new CL_PaymentCreditCard
        //                       {
        //                           CreditCard = config.CreditCardId,
        //                           CreditAcct = config.CuentaContable,
        //                           CreditCardNumber = cardCode,
        //                           CardValidUntil = DateTime.Now.AddYears(2),
        //                           VoucherNum = cardCode,
        //                           CreditSum = docTotal,
        //                           UTipoCompSRI = "18",
        //                           UCxsNumVoucher = cardCode,
        //                           UCxsAutVoucher = cardCode,
        //                           UCxsNumLote = "L" + cardCode
        //                       }
        //                   };

        //                  }


        //               Console.WriteLine($"{p.Serie} - {p.FormaPagoNombre} - {p.ValorFormaPago}");
        //           }
        //           string resultPago = await _conexion.GrabarPagoRecibidosCreditCard(_login, cabecerapago, lstfacturas, lstcreditcard, sessionId);

        //           // Ejemplo: mostrar en DataGridView (WinForms)
        //           // dataGridView1.DataSource = formasPago;
        //       }
        //       catch (Exception ex)
        //       {
        //           Console.WriteLine("Error al obtener las formas de pago: " + ex.Message);
        //       }

        //       try
        //       {
















        //           //if (!string.IsNullOrEmpty(tipoPago) && tipoPago.IndexOf("tarjeta", StringComparison.OrdinalIgnoreCase) >= 0)
        //           //    {
        //           //    // Datos de tarjeta de crédito
        //           //        var lstcreditcard = new List<CL_PaymentCreditCard>
        //           //        {
        //           //            new CL_PaymentCreditCard
        //           //            {
        //           //                CreditCard = config.CreditCardId,
        //           //                CreditAcct = config.CuentaContable,
        //           //                CreditCardNumber = cardCode,
        //           //                CardValidUntil = DateTime.Now.AddYears(2),
        //           //                VoucherNum = cardCode,
        //           //                CreditSum = docTotal,
        //           //                UTipoCompSRI = "18",
        //           //                UCxsNumVoucher = cardCode,
        //           //                UCxsAutVoucher = cardCode,
        //           //                UCxsNumLote = "L" + cardCode
        //           //            }
        //           //        };

        //           //    string resultPago = await _conexion.GrabarPagoRecibidosCreditCard(_login, cabecerapago, lstfacturas, lstcreditcard, sessionId);
        //           //    Console.WriteLine("✅ Pago Tarjeta creado: " + resultPago);
        //           //}
        //           //else
        //           //{
        //           //    // Efectivo o cheque
        //           //    string resultPago = await _conexion.GrabarPagoRecibidos(_login, cabecerapago, lstfacturas, sessionId);
        //           //    Console.WriteLine($"✅ Pago {tipoPago} creado: " + resultPago);
        //           //}
        //       }
        //       catch (Exception ex)
        //       {
        //           Console.WriteLine($"❌ Error al crear pago {tipoPago}: {ex.Message}");
        //       }
        //       finally
        //       {
        //           if (!string.IsNullOrEmpty(sessionId))
        //               _conexion.cl_logout(_login, sessionId);
        //       }
        //   }




        //       private async Task CrearPagoAsync_2(
        //string cardCode,
        //decimal docTotal,
        //long docEntry,
        //DateTime docDate,
        //string tipoPago,
        //int empresa=0)  // "Tarjeta", "Efectivo" o "Cheque"
        //       {

        //           int seriesdatos = 0;

        //           if (string.IsNullOrWhiteSpace(cardCode) || docEntry > 0)
        //           {
        //               Console.WriteLine("❌ Error: Parámetros inválidos (cardCode o docEntry vacíos).");
        //               return;
        //           }
        //           string sessionId = _conexion.Cl_login(_login);
        //           if (string.IsNullOrEmpty(sessionId))
        //           {
        //               Console.WriteLine("❌ Error: No se pudo iniciar sesión en SAP.");
        //               return;
        //           }


        //           try
        //           {   var formasPago = await ObtenerFormasPagoAsync(docEntry: docEntry, empresa: empresa);
        //               var lstcreditcard;
        //               Cl_orct cabecerapago = new Cl_orct
        //               {
        //                   CardCode = cardCode,
        //                   DocDate = DateTime.UtcNow,
        //                   Series = seriesdatos,
        //                   TaxDate = docDate,

        //               };
        //               foreach (var p in formasPago)
        //               {   var configs = await _bpmysql.ObtenerPaymentConfigsSqlAsync();
        //                   var config = configs.FirstOrDefault(c => c.TipoPago.Equals(p.FormaPagoNombre, StringComparison.OrdinalIgnoreCase));
        //                   seriesdatos = config.Series;
        //                   switch (tipoPago.ToUpper())
        //                   {
        //                       case "EFECTIVO":
        //                           cabecerapago.CashAccount = config.CuentaContable; // cuenta contable de caja
        //                           cabecerapago.CashSum = docTotal;
        //                           break;

        //                       case "CHEQUE":
        //                           cabecerapago.CashAccount = config.CuentaContable; // cuenta contable de caja
        //                           cabecerapago.CashSum = docTotal;
        //                           break;

        //                       case "RAPPI":
        //                           cabecerapago.CashAccount = config.CuentaContable; // cuenta contable de caja
        //                           cabecerapago.CashSum = docTotal;
        //                           break;

        //                       default:
        //                           cabecerapago.CashAccount = ""; // cuenta contable de caja
        //                           cabecerapago.CashSum = 0;
        //                           break;
        //                   }

        //                   if (!string.IsNullOrEmpty(tipoPago) && tipoPago.IndexOf("tarjeta", StringComparison.OrdinalIgnoreCase) >= 0)
        //                   {
        //                       // Datos de tarjeta de crédito
        //                      lstcreditcard = new List<CL_PaymentCreditCard>
        //                                      {
        //                                          new CL_PaymentCreditCard
        //                                          {
        //                                              CreditCard = config.CreditCardId,
        //                                              CreditAcct = config.CuentaContable,
        //                                              CreditCardNumber = cardCode,
        //                                              CardValidUntil = DateTime.Now.AddYears(2),
        //                                              VoucherNum = cardCode,
        //                                              CreditSum = docTotal,
        //                                              UTipoCompSRI = "18",
        //                                              UCxsNumVoucher = cardCode,
        //                                              UCxsAutVoucher = cardCode,
        //                                              UCxsNumLote = "L" + cardCode
        //                                          }
        //                                      };

        //                   }





        //               }



        //           }
        //           catch (Exception ex)
        //           {
        //               Console.WriteLine($"❌ Error al crear pago {tipoPago}: {ex.Message}");
        //           }
        //           finally
        //           {
        //               if (!string.IsNullOrEmpty(sessionId))
        //                   _conexion.cl_logout(_login, sessionId);
        //           }
        //       }

        /*

        public async Task CrearPagoAsync_(
    string cardCode,
    decimal docTotal,
    int docEntry,
    DateTime docDate,
    string tipoPago,
    int empresa = 0)
        {
            int seriesdatos = 0;

            // ===== VALIDACIÓN INICIAL =====
           if (string.IsNullOrWhiteSpace(cardCode) || docEntry <= 0)
            {
                Console.WriteLine("❌ Error: Parámetros inválidos (cardCode vacío o docEntry inválido).");
                return;
            }

            string sessionId = _conexion.Cl_login(_login);
            if (string.IsNullOrEmpty(sessionId))
            {
                Console.WriteLine("❌ Error: No se pudo iniciar sesión en SAP.");
                return;
            }

            try
            {
                // ========================================================
                //        1. LEER FORMAS DE PAGO DIRECTAMENTE DE SQL
                // ========================================================
                var formasPago = new List<FormaPago>();

                using (SqlConnection con = new SqlConnection(connectionStringSql))
                using (SqlCommand cmd = new SqlCommand("sp_obtener_formas_pago", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@docentry", docEntry);
                    cmd.Parameters.AddWithValue("@empresa", empresa);
                     await con.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            try
                            {
                                // Convertir siempre a string para evitar errores
                                string idFacturaRaw = reader["idfactura"]?.ToString().Trim();
                                if (idFacturaRaw == "-") idFacturaRaw = "";

                                formasPago.Add(new FormaPago
                                {
                                    Id = reader.SafeGetInt64("id"),
                                    IdFactura = idFacturaRaw,
                                    Serie = reader.SafeGetString("serie"),
                                    IdFormaPago = reader.SafeGetInt32("idformapago"),
                                    FormaPagoNombre = reader.SafeGetString("formapago"),
                                    CodFormaPago = reader.SafeGetInt32("codformapago"),
                                    RedValorTotal = reader.SafeGetDecimal("redvalortotal"),
                                    ValorFormaPago = reader.SafeGetDecimal("valorformapago"),
                                    ValorRecibido = reader.SafeGetDecimal("valorrecibido"),
                                    Empresa = reader.SafeGetInt32("empresa")
                                });
                            }
                            catch (Exception exRow)
                            {
                                Console.WriteLine("⚠ Error procesando fila SQL: " + exRow.Message);
                            }
                        }
                    }
                }

                if (!formasPago.Any())
                {
                    Console.WriteLine("⚠ No se encontraron formas de pago.");
                    return;
                }

                // ========================================================
                //             2. CREAR CABECERA DEL PAGO
                // ========================================================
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

                // ========================================================
                //        3. TRAER CONFIGURACIÓN DE CUENTAS
                // ========================================================
                var configs = await _bpmysql.ObtenerPaymentConfigsSqlAsync();
                var lstcreditcard = new List<CL_PaymentCreditCard>();

                // ========================================================
                //             4. PROCESAR CADA FORMA DE PAGO
                // ========================================================
                foreach (var p in formasPago)
                {
                    var config = configs.FirstOrDefault(c =>
                        c.TipoPago.Equals(p.FormaPagoNombre, StringComparison.OrdinalIgnoreCase));

                    if (config == null)
                    {
                        Console.WriteLine("⚠ Sin config para " + p.FormaPagoNombre);
                        continue;
                    }

                    seriesdatos = config.Series;
                    cabecerapago.Series = seriesdatos;

                    // Monto final
                    decimal monto = p.ValorFormaPago > 0 ? p.ValorFormaPago : docTotal;

                    // ----- EFECTIVO / CHEQUE / RAPPI -----
                    switch (tipoPago.ToUpperInvariant())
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
                    }

                    // ----- TARJETAS -----
                    if (tipoPago.ToUpper().Contains("TARJETA"))
                    {
                        lstcreditcard.Add(new CL_PaymentCreditCard
                        {
                            CreditCard = config.CreditCardId,
                            CreditAcct = config.CuentaContable,
                            CreditCardNumber = cardCode,
                            CardValidUntil = DateTime.Now.AddYears(2),
                            VoucherNum = cardCode,
                            CreditSum = monto,
                            UTipoCompSRI = "18",
                            UCxsNumVoucher = cardCode,
                            UCxsAutVoucher = cardCode,
                            UCxsNumLote = "L" + cardCode
                        });
                    }
                }

                // ========================================================
                //                 5. ENVIAR PAGO A SAP
                // ========================================================

                try {

                    string resultPago = await _conexion.GrabarPagoRecibidosCreditCard(
                         _login, cabecerapago, lstfacturas, lstcreditcard, sessionId

                     );

                    using (SqlConnection con = new SqlConnection(connectionStringSql))
                    using (SqlCommand cmd = new SqlCommand("sp_actualizar_pago_sap", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@docentry", docEntry);
                        cmd.Parameters.AddWithValue("@empresa", empresa);
                        cmd.Parameters.AddWithValue("@idpago", resultPago);
                        await con.OpenAsync();
                        await cmd.ExecuteNonQueryAsync(); // FALTABA
                    }




                }
                catch (Exception ex)
                {
                    Console.WriteLine("✅ Error creando Pago de  SAP.");
                }
               



               
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al crear pago ({tipoPago}): {ex.Message}");
            }
            finally
            {
                if (!string.IsNullOrEmpty(sessionId))
                    _conexion.cl_logout(_login, sessionId);
            }
        }


        */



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
                }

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

        //public async Task<string> GrabarOrdendeVentaAsync(JObject cabecera)
        //{
        //    string sessionId = string.Empty;

        //    try
        //    {
        //        // 1️⃣ Iniciar sesión en SAP
        //        sessionId = _conexion.Cl_login(_login);

        //        if (string.IsNullOrEmpty(sessionId))
        //        {
        //            Console.WriteLine("❌ Error: No se pudo iniciar sesión en SAP.");
        //            return "0";
        //        }

        //        // 2️⃣ Enviar la orden al Service Layer
        //        string docEntry = await _conexion.GrabarOrdendeVentaSapAsync(cabecera, sessionId);

        //        if (docEntry != "0")
        //        {
        //            Console.WriteLine($"✅ Orden registrada en SAP con DocEntry {docEntry}");

        //            // 3️⃣ Actualizar estado en MySQL
        //            string numAtCard = cabecera["NumAtCard"]?.ToString();
        //            if (!string.IsNullOrEmpty(numAtCard))
        //            {
        //               await _bpmysql.MarcarOrdendeVentaProcesadaSqlAsync(numAtCard, 1,docEntry);
        //                Console.WriteLine($"📌 Estado actualizado en MySQL para NumAtCard {numAtCard}");
        //            }
        //        }
        //        else
        //        {
        //            await GmailHelper.SendBatchResponseViaGmailAsync($" No se pudo actualizar la Orden { cabecera.ToString()}");
        //            Console.WriteLine("❌ No se pudo registrar la orden en SAP.");
        //        }

        //        return docEntry; // ✅ Devuelve siempre algo
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"❌ Error en GrabarOrdendeVentaAsync: {ex.Message}");
        //        return "0";
        //    }
        //    finally
        //    {
        //        // 4️⃣ Cerrar sesión SAP siempre
        //        if (!string.IsNullOrEmpty(sessionId))
        //            _conexion.cl_logout(_login, sessionId);
        //    }
        //}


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
