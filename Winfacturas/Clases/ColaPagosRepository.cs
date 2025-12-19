using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Winfacturas.Clases
{

    public class ColaPagosRepository : IColaPagosRepository
    {
        private readonly string _connectionString;

        public ColaPagosRepository(string connectionString)
        {
            _connectionString = connectionString;
        }



        public async Task InsertarFacturaPendientePagoAsync(
               string numAtCard,
               int empresa,
               string cardCode,
               decimal docTotal,
               DateTime docDate,
               string paymentType,
               int docEntrySap,
               string ccv,
               string consecutivo)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("dbo.sp_InsertInvoicePaymentQueue", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@NumAtCard", SqlDbType.VarChar, 50).Value = numAtCard;
                cmd.Parameters.Add("@Empresa", SqlDbType.Int).Value = empresa;
                cmd.Parameters.Add("@CardCode", SqlDbType.VarChar, 20).Value = cardCode;
                cmd.Parameters.Add("@DocTotal", SqlDbType.Decimal).Value = docTotal;
                cmd.Parameters.Add("@DocDate", SqlDbType.Date).Value = docDate;
                cmd.Parameters.Add("@PaymentType", SqlDbType.VarChar, 20).Value = paymentType;
                cmd.Parameters.Add("@DocEntrySap", SqlDbType.BigInt).Value = docEntrySap;
                cmd.Parameters.Add("@ccv", SqlDbType.VarChar, 50).Value = ccv;
                cmd.Parameters.Add("@consecutivo", SqlDbType.VarChar, 50).Value = consecutivo;

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }


        public async Task<List<FacturaPendientePago>> ObtenerPendientesAsync(int empresa, int max = 10)
        {
            var lista = new List<FacturaPendientePago>();

            const string sql = @"
SELECT TOP (@Max)
    Id, NumAtCard, DocEntrySap, CardCode,
    DocTotal, DocDate, PaymentType, Empresa
FROM invoice_payment_queue
WHERE Estado <> 1 AND Empresa = @Empresa and  PaymentType <>'Prepago'
ORDER BY Id;";

            SqlConnection conn = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Empresa", empresa);
            cmd.Parameters.AddWithValue("@Max", max);

            await conn.OpenAsync();
            SqlDataReader rd = await cmd.ExecuteReaderAsync();

            while (await rd.ReadAsync())
            {
                lista.Add(new FacturaPendientePago
                {
                    Id = rd.GetInt32(0),
                    NumAtCard = rd.GetString(1),
                    DocEntrySap = rd.GetInt32(2),
                    CardCode = rd.GetString(3),
                    DocTotal = rd.GetDecimal(4),
                    DocDate = rd.GetDateTime(5),
                    PaymentType = rd.GetString(6),
                    Empresa = rd.GetInt32(7),
                    CCV = rd.GetString(3)
                });
            }

            rd.Close();
            cmd.Dispose();
            conn.Dispose();

            return lista;
        }

        public async Task MarcarPagoProcesadoAsync(int id)
        {
            const string sql = "UPDATE invoice_payment_queue SET Estado = 1 WHERE Id = @Id";

            SqlConnection conn = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Id", id);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            cmd.Dispose();
            conn.Dispose();
        }

        public async Task MarcarErrorAsync(int id, string error)
        {
            const string sql = @"
UPDATE invoice_payment_queue
SET Estado = -1, Error = @Error
WHERE Id = @Id";

            SqlConnection conn = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Error", error);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            cmd.Dispose();
            conn.Dispose();
        }
    }



}
