using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;
using Newtonsoft.Json.Linq;
using System.Net;
using System.IO;
using Newtonsoft.Json;
using System.Configuration;

namespace Winfacturas
{
    public partial class Frm_Facturas : Form
    {

        private string connectionString = ConfigurationManager.AppSettings["connectionStringsql"];
        int paginaActual = 1;
        int tamanioPagina = 30;
        int totalPaginas = 1;


        public Frm_Facturas()
        {
            InitializeComponent();
        }

        private void Frm_Facturas_Load(object sender, EventArgs e)
        {
            //  CargarDatosFactura();
        }




        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        //private void btnBuscar_Click(object sender, EventArgs e)
        //{
        //    BuscarFacturasPorFechas();
        //}


        private void btnBuscar_Click(object sender, EventArgs e)
        {
            LimpiarDataGridView();
            paginaActual = 1;
            CargarFacturas();
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (paginaActual > 1)
            {
                paginaActual--;
                CargarFacturas();
            }
        }





        private void CargarFacturas()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand("sp_consultar_facturas_paginadas", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@fecha_inicio", dtpInicio.Value.Date);
                    cmd.Parameters.AddWithValue("@fecha_fin", dtpFin.Value.Date);
                    //    cmd.Parameters.AddWithValue("@cliente_nombre", string.IsNullOrWhiteSpace(txtCliente.Text) ? null : txtCliente.Text.Trim());
                    //   cmd.Parameters.AddWithValue("@estado_factura", cmbEstado.SelectedItem.ToString() == "Todos" ? null : cmbEstado.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@pagina", paginaActual);
                    cmd.Parameters.AddWithValue("@tamanio_pagina", tamanioPagina);

                    try
                    {
                        conn.Open();
                        DataTable dt = new DataTable();
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;

                        // Agrega columna con checkbox si no existe
                        if (!dataGridView1.Columns.Contains("Seleccionar"))
                        {
                            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
                            chk.Name = "Seleccionar";
                            chk.HeaderText = "✔";
                            chk.Width = 30;


                            dataGridView1.Columns.Insert(0, chk);

                        }


                        //     SeleccionarCheckBoxEnDataGridView(true); // Para marcar todos

                        // Opcional: obtener total de páginas desde otra consulta
                        if (dt.Rows.Count > 0)
                        {
                            int totalRegistros = Convert.ToInt32(dt.Rows[0]["total_registros"]);
                            totalPaginas = (int)Math.Ceiling(totalRegistros / (double)tamanioPagina);
                        }



                        lblPagina.Text = $"Página {paginaActual} de {totalPaginas}";
                        btnAnterior.Enabled = paginaActual > 1;
                        btnSiguiente.Enabled = paginaActual < totalPaginas;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void btnSiguiente_Click_1(object sender, EventArgs e)
        {
            if (paginaActual < totalPaginas)
            {
                paginaActual++;
                CargarFacturas();
            }
        }

        private void btnAnterior_Click_1(object sender, EventArgs e)
        {
            if (paginaActual > 1)
            {
                paginaActual--;
                CargarFacturas();
            }
        }

        private void SeleccionarCheckBoxEnDataGridView(bool seleccionarTodo = true)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // Puedes aplicar condiciones aquí si no quieres seleccionar todo
                row.Cells["Seleccionar"].Value = seleccionarTodo;
            }
        }

        private void DeseleccionarTodos()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells["Seleccionar"].Value = false;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarDataGridView();
        }

        // Función para limpiar el DataGridView
        private void LimpiarDataGridView()
        {
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
        }



        private static string login(cl_login usuariologin)
        {
            string urls = usuariologin.url + "/b1s/v1/Login";
            LoginRequests loginRequest = new LoginRequests()
            {
                UserName = usuariologin.user,
                Password = usuariologin.password,
                CompanyDB = usuariologin.bases
            };

            string jsonRequestBody = JsonConvert.SerializeObject(loginRequest);
            // Make the request
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(urls);
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = "POST";
            httpWebRequest.KeepAlive = true;
            httpWebRequest.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
            httpWebRequest.ServicePoint.Expect100Continue = false;
            using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
            {
                streamWriter.Write(jsonRequestBody);
            }


            try
            {
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    var result = streamReader.ReadToEnd();
                    var responseInstance = JsonConvert.DeserializeObject<LoginResponse>(result);

                    Console.WriteLine("Logged in successfully.");
                    return responseInstance.SessionId;


                }

            }
            catch (Exception ex)
            { return null; }



        }
        private static void Logout(cl_login cl, string sessionId)
        {
            string logoutUrl = cl.url + "/b1s/v1/Logout";

            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(logoutUrl);
                request.Method = "POST";
                request.KeepAlive = true;
                request.Accept = "application/json";
                request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
                request.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
                request.ServicePoint.Expect100Continue = false;
                //httpWebRequest.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
                //httpWebRequest.ServicePoint.Expect100Continue = false;



                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    if (response.StatusCode == HttpStatusCode.NoContent
                        || response.StatusCode == HttpStatusCode.OK)
                    {
                        Console.WriteLine("Logged out successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Logout failed. Status code: " + response.StatusCode);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred during logout: " + ex.Message);
            }
        }
        private void btnprocesar_Click(object sender, EventArgs e)
        {

           

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                bool estaSeleccionado = false;

                if (row.Cells["Seleccionar"].Value != null)
                {
                    estaSeleccionado = Convert.ToBoolean(row.Cells["Seleccionar"].Value);
                }

                if (estaSeleccionado)
                {
                    // Aquí extraes los datos necesarios
                    string cliente = row.Cells["cliente"].Value?.ToString();
                    string numeroFactura = row.Cells["numerofactura"].Value?.ToString();
                    string numeroAutorizacion = row.Cells["numeroautorizacion"].Value?.ToString();
                    string valorTotal = row.Cells["valortotalfactura"].Value?.ToString();

                    JArray listinvoice = new JArray();
                    JArray listcheck = new JArray();


                    JObject cabecera = new JObject
                        {   {"DocDate",row.Cells["fecha"].Value?.ToString()},
                            {"DocDueDate",row.Cells["fecha"].Value?.ToString()},
                            {"CardCode","C" + row.Cells["idcliente"].Value?.ToString()},
                            {"NumAtCard", row.Cells["numerofactura"].Value?.ToString() },
                            {"DocTotal", row.Cells["valortotalfactura"].Value?.ToString()},
                            {"Comments","VENTAS" },
                            {"JournalMemo","VENTAS" },
                            {"Series", row.Cells["Series"].Value?.ToString() },
                            {"TaxDate", row.Cells["cliente"].Value?.ToString() },
                            {"FederalTaxID", row.Cells["idcliente"].Value?.ToString()},
                            {"DiscountPercent", row.Cells["porcentajedescuento"].Value?.ToString()},
                            {"VatSum", System.Convert.ToDecimal(row.Cells["valortotalfactura"].Value?.ToString()) },
                            {"DocTotalSys", System.Convert.ToDecimal(row.Cells["valortotalfactura"].Value?.ToString())},
                            {"FolioPrefixString","FV"},
                            {"FolioNumber",  System.Convert.ToInt32(row.Cells["folio"].Value?.ToString()) },
                            {"PayToCode", "PRINCIPAL" },
                            {"TotalDiscount", System.Convert.ToDecimal(row.Cells["valordescuento"].Value?.ToString()) },
                            {"U_NUM_AUTOR", row.Cells["numeroautorizacion"].Value?.ToString() },
                            {"U_Exx_IP_Pago", "01" },
                            {"U_Exx_IP_Pais", "593" },
                            {"U_tipo_comprob", "18" },
                            {"U_DOC_DECLARABLE", "N" },



                          
                          };
                        using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        using (MySqlCommand cmd = new MySqlCommand("sp_detalle_factura_cliente", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                           cmd.Parameters.AddWithValue("@p_idfactura", System.Convert.ToDecimal(row.Cells["idfactura"].Value?.ToString()));
                          //  cmd.Parameters.AddWithValue("@p_idfactura", 103897899);
                            //103897899
                            var reader = cmd.ExecuteReader();
                            while (reader.Read())
                            {   JObject detinvoice = new JObject
                                {
                                        {"ItemCode", reader.GetString("ItemCode") },
                                        {"Quantity",  reader.GetDecimal("Quantity")},
                                        {"Price", reader.GetDecimal("Price") },
                                        {"PriceAfterVAT", reader.GetDecimal("PriceAfterVAT") },
                                        {"VatGroup",reader.GetString("TaxCode") },
                                        {"LineTotal", reader.GetDecimal("LineTotal")},
                                        {"TaxTotal",reader.GetDecimal("TaxTotal") },
                                        {"UnitPrice",reader.GetDecimal("UnitPrice") },
    
                                   };
                                listinvoice.Add(detinvoice);
                            }
                        }
                    }
                        cabecera.Add("DocumentLines", listinvoice);
                        cl_login cl = new cl_login();
                        var respuesta = login(cl);
                        if (respuesta != null)
                        {
                                 string res = GrabarFactura(cl, respuesta, cabecera);
                                if (res != null) {
                            // se actualiza 
                                CambiarEstadoFactura(
                                    System.Convert.ToInt32(row.Cells["idFactura"].Value?.ToString())
                                    , 1
                                    , connectionString
                                    )
;                               }

                        }




                    }


            }



        }

        private static string GrabarFactura(cl_login cl, string sessionId, JObject cabecera)
        {
            string postingUrl = cl.url + "/b1s/v1/Invoices";


            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(postingUrl);
                request.Method = "POST";
                request.KeepAlive = true;
                request.ContentType = "application/json";
                request.Accept = "application/json";
                request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
                request.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
                request.ServicePoint.Expect100Continue = false;
                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(cabecera);
                    streamWriter.Flush();
                    streamWriter.Close();
                }
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    var result = "";
                    using (var streamReader = new StreamReader(response.GetResponseStream()))
                    {
                        result = streamReader.ReadToEnd();
                    }

                    if (response.StatusCode == HttpStatusCode.Created)
                    {
                        JObject jsonObject = JObject.Parse(result);

                        // Extract the meaningful values
                        int docEntry = (int)jsonObject["DocEntry"];
                        int docNum = (int)jsonObject["DocNum"];

                        Console.WriteLine(string.Format("Sales Order added successfully with DocEntry = {0} and DocNum = {1}", docEntry, docNum));
                        return docEntry.ToString();
                    }
                    else
                    {
                        Console.WriteLine("Failed to add Sales Order. Status code: " + response.StatusCode);
                        return "0";
                    }
                }


            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while adding the Sales Order: " + ex.Message);
                return "0";

            }




        }

        private void chckgrid_CheckedChanged(object sender, EventArgs e)
        {
            if (chckgrid.Checked)
            {
                SeleccionarCheckBoxEnDataGridView(true);
            }
            else
            {
                SeleccionarCheckBoxEnDataGridView(false);
            }

        }

        public void CambiarEstadoFactura(long idFactura, int nuevoEstado, string conexion)
        {
            using (MySqlConnection conn = new MySqlConnection(conexion))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("sp_actualizar_estado_factura", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_idfactura", idFactura);
                cmd.Parameters.AddWithValue("@p_estado", nuevoEstado);

                cmd.ExecuteNonQuery();
            }
        }




    }
}