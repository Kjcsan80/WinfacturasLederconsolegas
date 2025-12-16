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
            int docEntrySap,
            string cardCode,
            decimal docTotal,
            DateTime docDate,
            string paymentType,
            int empresa)
        {
            const string sql = @"
MERGE invoice_payment_queue AS target
USING (SELECT @NumAtCard AS NumAtCard, @Empresa AS Empresa) AS source
ON target.NumAtCard = source.NumAtCard AND target.Empresa = source.Empresa
WHEN NOT MATCHED THEN
INSERT (
    NumAtCard, DocEntrySap, CardCode, DocTotal, DocDate,
    PaymentType, Empresa, Estado
)
VALUES (
    @NumAtCard, @DocEntrySap, @CardCode, @DocTotal, @DocDate,
    @PaymentType, @Empresa, 0
);";

            SqlConnection conn = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@NumAtCard", numAtCard);
            cmd.Parameters.AddWithValue("@DocEntrySap", docEntrySap);
            cmd.Parameters.AddWithValue("@CardCode", cardCode);
            cmd.Parameters.AddWithValue("@DocTotal", docTotal);
            cmd.Parameters.AddWithValue("@DocDate", docDate);
            cmd.Parameters.AddWithValue("@PaymentType", paymentType);
            cmd.Parameters.AddWithValue("@Empresa", empresa);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            cmd.Dispose();
            conn.Dispose();
        }

        public async Task<List<FacturaPendientePago>> ObtenerPendientesAsync(int empresa, int max = 10)
        {
            var lista = new List<FacturaPendientePago>();

            const string sql = @"
SELECT TOP (@Max)
    Id, NumAtCard, DocEntrySap, CardCode,
    DocTotal, DocDate, PaymentType, Empresa
FROM invoice_payment_queue
WHERE Estado = 0 AND Empresa = @Empresa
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
                    Empresa = rd.GetInt32(7)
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
