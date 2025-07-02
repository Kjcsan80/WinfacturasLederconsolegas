using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;

namespace Winfacturas.Clases
{


    using System;
    using System.Data;
    using MySql.Data.MySqlClient;

    public class InvoiceRepository
    {
        private readonly string _connectionString;

        public InvoiceRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DataTable Getpagosfacturas(int invoiceId)
        {
            var resultTable = new DataTable();

            using (var connection = new MySqlConnection(_connectionString))
            {
                using (var command = new MySqlCommand("Getpagosfacturas", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@p_idfactura", invoiceId);

                    try
                    {
                        connection.Open();
                        using (var reader = command.ExecuteReader())
                        {
                            resultTable.Load(reader);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Manejar el error adecuadamente
                        Console.WriteLine($"Error: {ex.Message}");
                        throw;
                    }
                }
            }

            return resultTable;
        }
    }





}
