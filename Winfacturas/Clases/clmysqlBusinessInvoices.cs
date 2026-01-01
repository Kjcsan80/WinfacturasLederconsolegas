using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Data.SqlClient;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Configuration;
using Microsoft.IdentityModel.Abstractions;

namespace Winfacturas.Clases
{

    internal class clmysqlBusinessInvoices
    {
        private string connectionString = "Server=localhost;Database=lederconsoledb;Uid=root;Pwd=toor;";
        private string connectionStringSql = ConfigurationManager.AppSettings["connectionStringsql"];
        public async Task<bool> ActualizarNCSapAsync(string idNotaCredito, int estado)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    using (var cmd = new MySqlCommand("sp_ActualizarNotaCredito", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        // Parámetros
                        cmd.Parameters.AddWithValue("p_idNotaCredito", idNotaCredito);
                        cmd.Parameters.AddWithValue("p_estado", estado);

                        int filasAfectadas = await cmd.ExecuteNonQueryAsync();

                        return filasAfectadas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores
                Console.WriteLine($"Error al actualizar nota: {ex.Message}");
                return false;
            }
        }
        public async Task ActualizarEstadoInvoice(string idFactura, int nuevoEstado,int empresa,string DocEntry)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("sp_actualizar_estado_factura_batch", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_idfactura", idFactura);
                cmd.Parameters.AddWithValue("@p_estado", nuevoEstado);
                cmd.Parameters.AddWithValue("@p_empresa", empresa);
                cmd.Parameters.AddWithValue("@p_DocEntry", DocEntry);
                cmd.ExecuteNonQuery();
            }
        }


        public async Task InsertarFacturaPendientePagoAsync(
    string numAtCard,
    int docEntrySap,
    string cardCode,
    decimal docTotal,
    DateTime docDate,
    string paymentType,
    int empresa,
            string ccv,
            string consecutivo

            )
        {
            const string sql = @"
MERGE invoice_payment_queue AS target
USING (SELECT @NumAtCard AS NumAtCard, @Empresa AS Empresa) AS source
ON target.NumAtCard = source.NumAtCard
AND target.Empresa = source.Empresa   AND target.ccv  = source.ccv
WHEN NOT MATCHED THEN
    INSERT (
        NumAtCard,
        DocEntrySap,
        CardCode,
        DocTotal,
        DocDate,
        PaymentType,
        Empresa,
        Estado,
        ccv,
        consecutivo
    )
    VALUES (
        @NumAtCard,
        @DocEntrySap,
        @CardCode,
        @DocTotal,
        @DocDate,
        @PaymentType,
        @Empresa,
        0,
        @ccv,
        @consecutivo
    );
";

            using (var conn = new SqlConnection(connectionStringSql))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@NumAtCard", numAtCard);
                cmd.Parameters.AddWithValue("@DocEntrySap", docEntrySap);
                cmd.Parameters.AddWithValue("@CardCode", cardCode);
                cmd.Parameters.AddWithValue("@DocTotal", docTotal);
                cmd.Parameters.AddWithValue("@DocDate", docDate);
                cmd.Parameters.AddWithValue("@PaymentType", paymentType);
                cmd.Parameters.AddWithValue("@Empresa", empresa);
                cmd.Parameters.AddWithValue("@ccv", ccv);
                cmd.Parameters.AddWithValue("@consecutivo", consecutivo);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }

     /*       
            try
            {
                using (var conn = new SqlConnection(connectionStringSql))
                {
                    await conn.OpenAsync();

                    using (var cmd = new SqlCommand("sp_actualizar_estado_factura_batch", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new SqlParameter("@p_idfactura", SqlDbType.VarChar, 50) { Value = idFactura });
                        cmd.Parameters.Add(new SqlParameter("@p_estado", SqlDbType.Int) { Value = nuevoEstado });
                        cmd.Parameters.Add(new SqlParameter("@p_empresa", SqlDbType.Int) { Value = empresa });
                        cmd.Parameters.Add(new SqlParameter("@p_DocEntry", SqlDbType.VarChar, 50) { Value = docEntry });
                        cmd.Parameters.Add(new SqlParameter("@p_serie", SqlDbType.VarChar, 50) { Value = ccv });
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"[SQL Error] {sqlEx.Number}: {sqlEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error general al actualizar factura: {ex.Message}");
            }
     */

        }


        public List<PaymentConfig> ObtenerPaymentConfigs()
        {
            var lista = new List<PaymentConfig>();

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("sp_get_payment_config", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new PaymentConfig
                            {
                                TipoPago = reader.GetString("PaymentType"),
                                CuentaContable = reader.GetString("CashAccount"),
                                Series = reader.GetInt32("DefaultSeries"),
                                CreditCardId = reader.GetInt32("CreditCardId")                         
                            });
                        }
                    }
                }
            }

            return lista;
        }
        public async Task MarcarOrdendeVentaProcesadaAsync(string NumAtCard, int valorSAP = 1)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                using (var cmd = new MySqlCommand("sp_ActualizarOrderVentasSAP", connection))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    // Parámetros
                    cmd.Parameters.AddWithValue("p_IdNumeroMovimiento", NumAtCard);
                    cmd.Parameters.AddWithValue("p_ValorSAP", valorSAP);

                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        /// <summary>
        /// version en sql
        /// </summary>
        /// <param name="idNotaCredito"></param>
        /// <param name="estado"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<bool> ActualizarNCSqlAsync(string idNotaCredito, int estado, CancellationToken cancellationToken = default)
        {
            try
            {
                using (var connection = new SqlConnection(connectionStringSql))
                {
                    await connection.OpenAsync(cancellationToken);

                    using (var cmd = new SqlCommand("sp_ActualizarNotaCredito", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new SqlParameter("@p_idNotaCredito", SqlDbType.VarChar, 50) { Value = idNotaCredito });
                        cmd.Parameters.Add(new SqlParameter("@p_estado", SqlDbType.Int) { Value = estado });

                        int filasAfectadas = await cmd.ExecuteNonQueryAsync(cancellationToken);

                        return filasAfectadas > 0;
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"[SQL Error] {sqlEx.Number}: {sqlEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error general al actualizar nota de crédito SQL: {ex.Message}");
                return false;
            }
        }
        public async Task ActualizarEstadoInvoiceSqlAsync(string idFactura, int nuevoEstado, string ccv, int empresa, string docEntry)
        {
            try
            {
                using (var conn = new SqlConnection(connectionStringSql))
                {
                    await conn.OpenAsync();

                    using (var cmd = new SqlCommand("sp_actualizar_estado_factura_batch", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new SqlParameter("@p_idfactura", SqlDbType.VarChar, 50) { Value = idFactura });
                        cmd.Parameters.Add(new SqlParameter("@p_estado", SqlDbType.Int) { Value = nuevoEstado });
                        cmd.Parameters.Add(new SqlParameter("@p_empresa", SqlDbType.Int) { Value = empresa });
                        cmd.Parameters.Add(new SqlParameter("@p_DocEntry", SqlDbType.VarChar, 50) { Value = docEntry });
                        cmd.Parameters.Add(new SqlParameter("@p_serie", SqlDbType.VarChar, 50) { Value = ccv });
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"[SQL Error] {sqlEx.Number}: {sqlEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error general al actualizar factura: {ex.Message}");
            }
        }
        public async Task<List<PaymentConfig>> ObtenerPaymentConfigsSqlAsync()
        {
            var lista = new List<PaymentConfig>();

            try
            {
                using (var conn = new SqlConnection(connectionStringSql))
                {
                    await conn.OpenAsync();

                    using (var cmd = new SqlCommand("sp_get_payment_config", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                lista.Add(new PaymentConfig
                                {
                                    TipoPago = reader["PaymentType"] != DBNull.Value ? reader["PaymentType"].ToString() : string.Empty,
                                    CuentaContable = reader["CashAccount"] != DBNull.Value ? reader["CashAccount"].ToString() : string.Empty,
                                    Series = reader["DefaultSeries"] != DBNull.Value ? Convert.ToInt32(reader["DefaultSeries"]) : 0,
                                    CreditCardId = reader["CreditCardId"] != DBNull.Value ? Convert.ToInt32(reader["CreditCardId"]) : 0
                                });
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"[SQL Error] {sqlEx.Number}: {sqlEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error general al obtener configuraciones de pago: {ex.Message}");
            }

            return lista;
        }
        public async Task MarcarOrdendeVentaProcesadaSqlAsync(string NumAtCard, int valorSAP = 1, string docentry="")
        {
            if (string.IsNullOrWhiteSpace(NumAtCard))
                throw new ArgumentException("El parámetro 'NumAtCard' no puede ser nulo o vacío.", nameof(NumAtCard));

            try
            {
                using (var connection = new SqlConnection(connectionStringSql))
                {
                    await connection.OpenAsync();

                    using (var cmd = new SqlCommand("sp_ActualizarOrderVentasSAP", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Parámetros
                        cmd.Parameters.AddWithValue("@p_IdNumeroMovimiento", NumAtCard);
                        cmd.Parameters.AddWithValue("@p_ValorSAP", valorSAP);
                        cmd.Parameters.AddWithValue("@p_DocEntry", Convert.ToInt32(docentry));
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"[SQL Error] {sqlEx.Number}: {sqlEx.Message}");
                throw; // Puedes quitar este throw si no quieres que propague el error
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error general al actualizar la orden de venta: {ex.Message}");
                throw;
            }
        }
    }


}
