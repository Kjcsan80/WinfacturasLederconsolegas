using Lederconsole.Modelos;
using Microsoft.IdentityModel.Abstractions;
using Microsoft.TeamFoundation.TestManagement.WebApi;
using MySql.Data.MySqlClient;
using Mysqlx.Cursor;
using MySqlX.XDevAPI;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using Winfacturas.Clases;

using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static Winfacturas.Clases.InvoiceServices;
using TextBox = System.Windows.Forms.TextBox;
using Microsoft.VisualStudio.Services.Users;
using System.Windows.Media.Media3D;


namespace Winfacturas
{
    public partial class Frm_Facturas : Form
    {

        private string connectionString = ConfigurationManager.AppSettings["connectionStringsql"];
        private string connectionStringSql = ConfigurationManager.AppSettings["connectionStringsql"];
        private const int MAX_CONCURRENT_PAGOS = 3;
        private CancellationTokenSource _pagosCts;
        private readonly cl_login _conexion;

       private readonly Login_ _login;
        private readonly clmysqlBusinessInvoices _bpmysql;


        int paginaActual = 1;
        int tamanioPagina =30;
        int paginas = 0;

        string serviceLayerUrl_ = "https://192.168.11.254:50000/b1s/v1/";
        string usersap_ = ConfigurationManager.AppSettings["User"];
        string passwordsap_ = ConfigurationManager.AppSettings["Password"];
        string companydb_ = ConfigurationManager.AppSettings["Bases"];

        int totalPaginas = 1;


        public Frm_Facturas()
        {
            cl_login _conexion = new cl_login();
            clmysqlBusinessInvoices _bpmysql = new clmysqlBusinessInvoices();


            InitializeComponent();


        }

        private void Frm_Facturas_Load(object sender, EventArgs e)
        {
            var opciones = new List<EmpresaOption>
            {
                new EmpresaOption { Codigo = "1", Nombre = "Empresa ICG" },
                new EmpresaOption { Codigo = "0", Nombre = "Empresa zencillo" },
                //new EmpresaOption { Codigo = "T", Nombre = "Todas las Empresas" }
            };

            var opciones2 = new List<DocumentosOption>
            {
                new DocumentosOption { Codigo = "1", Nombre = "Notas de Credito" },
                new DocumentosOption { Codigo = "0", Nombre = "Factura" },
                new DocumentosOption   { Codigo = "2", Nombre = "Ordenes" },
                 new DocumentosOption   { Codigo = "3", Nombre = "Pagos" },
                   new DocumentosOption   { Codigo = "4", Nombre = "EliminarPagos" },
                      new DocumentosOption   { Codigo = "5", Nombre = "CancelarFacturas" },
            };


            var opciones3 = new List<DocumentosOption>
            {
                new DocumentosOption { Codigo = "0", Nombre = "" },
                new DocumentosOption { Codigo = "1", Nombre = "EFECTIVO" },
                new DocumentosOption { Codigo = "2", Nombre = "TARJETA" },
                new DocumentosOption   { Codigo = "3", Nombre = "RAPPI" },
            };

            cbempresa.DataSource = opciones;
            cbempresa.DisplayMember = "Nombre"; // Lo que se muestra
            cbempresa.ValueMember = "Codigo";   // El valo
            cbempresa.SelectedValue = "0";

            cbdocumentos.DataSource = opciones2;
            cbdocumentos.DisplayMember = "Nombre"; // Lo que se muestra
            cbdocumentos.ValueMember = "Codigo";   // El valo
            cbdocumentos.SelectedValue = "0";


            this.cboformapago.DataSource = opciones3;
            cbdocumentos.DisplayMember = "Nombre"; // Lo que se muestra
            cbdocumentos.ValueMember = "Codigo";   // El valo
            cbdocumentos.SelectedValue = "";


            progressBarFacturas.Visible = false;
            lblProgresoFacturas.Visible = false;
            lblProgresoFacturas.Text = "";


        }
        private async Task btnBuscar_ClickAsync(object sender, EventArgs e)
        {
            LimpiarDataGridView();
            // CargarResumen();
            await CargarResumenSqlAsync(6);
            switch (cbdocumentos.SelectedValue.ToString())
                {
                        case "0":
                                paginaActual = 1;
                                CargarFacturas();
                                break;
                        case "1":
                                paginaActual = 1;
                                CargarNotasCredito();
                                break;
                        default:
                                paginaActual = 1;
                                this.CargarOrdenes();
                             break;
                }

          
           

        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (cbdocumentos.SelectedValue.ToString() == "0")
            {
                if (paginaActual > 1)
                {
                    paginaActual--;
                    CargarFacturas();
                }

            }
            else {

                if (paginaActual > 1)
                {
                    paginaActual--;
                    CargarNotasCredito();
                }

            }
                
        }


        private void CargarFacturas()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {   using (MySqlCommand cmd = new MySqlCommand("sp_consultar_facturas_paginada_icg", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@fecha_inicio", dtpInicio.Value.Date);
                    cmd.Parameters.AddWithValue("@fecha_fin", dtpFin.Value.Date);

           
                    cmd.Parameters.AddWithValue("@empresa",this.cbempresa.SelectedValue);
                    cmd.Parameters.AddWithValue("@cliente_nombre",  DBNull.Value );

                    cmd.Parameters.AddWithValue("@pagina", paginaActual);
                    cmd.Parameters.AddWithValue("@tamanio_pagina", tamanioPagina);

                    try
                    {
                        conn.Open();
                        DataTable dt = new DataTable();
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;

                        // Columna checkbox si no existe
                        if (!dataGridView1.Columns.Contains("Seleccionar"))
                        {
                            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
                            chk.Name = "Seleccionar";
                            chk.HeaderText = "✔";
                            chk.Width = 30;
                            dataGridView1.Columns.Insert(0, chk);
                        }

                        // Calcular total de páginas
                        if (dt.Rows.Count > 0)
                        {
                            int totalRegistros = Convert.ToInt32(dt.Rows[0]["total_registros"]);
                            totalPaginas = (int)Math.Ceiling(totalRegistros / (double)tamanioPagina);
                        }
                        else
                        {
                            totalPaginas = 1;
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



        private async Task CargarFacturasAsync()
        {
            string formaPago = cboformapago.SelectedValue?.ToString();
            DateTime fechaEmisionFin;
            DateTime fechaEmisionIni = dtpInicio.Value.Date;


        
            if (int.TryParse(txtpaginas.Text, out tamanioPagina))
            {
             //   MessageBox.Show("Número de páginas: " + tamanioPagina);
            }
            else
            {
                MessageBox.Show("Ingrese un valor numérico válido.");
            }





            if (cbempresa.SelectedValue == "0")
            {
                fechaEmisionFin = dtpFin.Value.Date.AddDays(1).AddHours(7).AddSeconds(-1); // más limpio: 23:59:59
            }
            else {
                 fechaEmisionFin = dtpFin.Value.Date.AddDays(1).AddSeconds(-1);

            }
                using (SqlConnection conn = new SqlConnection(connectionStringSql))
                using (SqlCommand cmd = new SqlCommand("sp_consultar_facturas_paginada_icg", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@fecha_inicio", fechaEmisionIni);
                    cmd.Parameters.AddWithValue("@fecha_fin", fechaEmisionFin);
                    cmd.Parameters.AddWithValue("@empresa", cbempresa.SelectedValue);
                    cmd.Parameters.AddWithValue("@forma_pago", string.IsNullOrEmpty(formaPago) ? (object)DBNull.Value : formaPago);
                    cmd.Parameters.AddWithValue("@cliente_nombre", DBNull.Value);
                    cmd.Parameters.AddWithValue("@pagina", paginaActual);
                    cmd.Parameters.AddWithValue("@tamanio_pagina", tamanioPagina);

                    try
                    {
                        await conn.OpenAsync();

                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            await Task.Run(() => da.Fill(dt)); // evita bloquear UI
                        }

                        // ⚙️ CONFIGURACIÓN GENERAL DEL GRID
                        dataGridView1.DataSource = dt;



                        dataGridView1.AllowUserToAddRows = false;
                        dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                        dataGridView1.ReadOnly = false; // 🔓 habilita edición general
                        dataGridView1.EditMode = DataGridViewEditMode.EditOnEnter;

                        // ✅ Agregar checkbox solo si no existe
                        if (dataGridView1.Columns["Seleccionar"] == null)
                        {
                            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn
                            {
                                Name = "Seleccionar",
                                HeaderText = "✔",
                                Width = 35,
                                TrueValue = true,
                                FalseValue = false,
                                ThreeState = false,
                                ReadOnly = false
                            };
                            dataGridView1.Columns.Insert(0, chk);
                        }

                        // 🔒 Solo el checkbox editable
                        foreach (DataGridViewColumn col in dataGridView1.Columns)
                            col.ReadOnly = col.Name != "Seleccionar";

                        // 🔄 Forzar confirmación inmediata del clic en checkbox
                        dataGridView1.CurrentCellDirtyStateChanged -= DataGridView1_CurrentCellDirtyStateChanged;
                        dataGridView1.CurrentCellDirtyStateChanged += DataGridView1_CurrentCellDirtyStateChanged;

                        // 📄 Calcular total de páginas
                        if (dt.Rows.Count > 0 && dt.Columns.Contains("total_registros"))
                        {
                            int totalRegistros = Convert.ToInt32(dt.Rows[0]["total_registros"]);
                            totalPaginas = (int)Math.Ceiling(totalRegistros / (double)tamanioPagina);
                        }
                        else
                        {
                            totalPaginas = 1;
                        }

                        lblPagina.Text = $"Página {paginaActual} de {totalPaginas}";
                        btnAnterior.Enabled = paginaActual > 1;
                        btnSiguiente.Enabled = paginaActual < totalPaginas;
                    }
                    catch (SqlException sqlEx)
                    {
                        MessageBox.Show($"Error SQL: {sqlEx.Message}", "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error general: {ex.Message}", "Error general", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
        }

        private void DataGridView1_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataGridView1.IsCurrentCellDirty)
            {
                dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }





        private void CargarNotasCredito()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand("sp_consultar_nc_paginada_icg", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@fecha_inicio", dtpInicio.Value.Date);
                    cmd.Parameters.AddWithValue("@fecha_fin", dtpFin.Value.Date);


                    cmd.Parameters.AddWithValue("@empresa", this.cbempresa.SelectedValue);
                    cmd.Parameters.AddWithValue("@cliente_nombre", DBNull.Value);

                    cmd.Parameters.AddWithValue("@pagina", paginaActual);
                    cmd.Parameters.AddWithValue("@tamanio_pagina", tamanioPagina);

                    try
                    {
                        conn.Open();
                        DataTable dt = new DataTable();
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;

                        // Columna checkbox si no existe
                        if (!dataGridView1.Columns.Contains("Seleccionar"))
                        {
                            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
                            chk.Name = "Seleccionar";
                            chk.HeaderText = "✔";
                            chk.Width = 30;
                            dataGridView1.Columns.Insert(0, chk);
                        }

                        // Calcular total de páginas
                        if (dt.Rows.Count > 0)
                        {
                            int totalRegistros = Convert.ToInt32(dt.Rows[0]["total_registros"]);
                            totalPaginas = (int)Math.Ceiling(totalRegistros / (double)tamanioPagina);
                        }
                        else
                        {
                            totalPaginas = 1;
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
        private async Task CargarNotasCreditoAsync()
        {
            // Validaciones previas
            if (dtpFin.Value.Date < dtpInicio.Value.Date)
            {
                MessageBox.Show("La fecha final no puede ser menor que la fecha inicial.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbempresa.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar una empresa.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionStringSql))
            using (SqlCommand cmd = new SqlCommand("sp_consultar_nc_paginada_icg", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@fecha_inicio", dtpInicio.Value.Date);
                cmd.Parameters.AddWithValue("@fecha_fin", dtpFin.Value.Date);
                cmd.Parameters.AddWithValue("@empresa", cbempresa.SelectedValue);
                cmd.Parameters.AddWithValue("@cliente_nombre", DBNull.Value);
                cmd.Parameters.AddWithValue("@pagina", paginaActual);
                cmd.Parameters.AddWithValue("@tamanio_pagina", tamanioPagina);

                try
                {
                    await conn.OpenAsync();

                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        await Task.Run(() => da.Fill(dt)); // evita bloquear la UI
                    }


                    dataGridView1.DataSource = dt;



                    dataGridView1.AllowUserToAddRows = false;
                    dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dataGridView1.ReadOnly = false; // 🔓 habilita edición general
                    dataGridView1.EditMode = DataGridViewEditMode.EditOnEnter;

                    // ✅ Agregar checkbox solo si no existe
                    if (dataGridView1.Columns["Seleccionar"] == null)
                    {
                        DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn
                        {
                            Name = "Seleccionar",
                            HeaderText = "✔",
                            Width = 35,
                            TrueValue = true,
                            FalseValue = false,
                            ThreeState = false,
                            ReadOnly = false
                        };
                        dataGridView1.Columns.Insert(0, chk);
                    }

                    // 🔒 Solo el checkbox editable
                    foreach (DataGridViewColumn col in dataGridView1.Columns)
                        col.ReadOnly = col.Name != "Seleccionar";

                    // 🔄 Forzar confirmación inmediata del clic en checkbox
                    dataGridView1.CurrentCellDirtyStateChanged -= DataGridView1_CurrentCellDirtyStateChanged;
                    dataGridView1.CurrentCellDirtyStateChanged += DataGridView1_CurrentCellDirtyStateChanged;

                    // 📄 Calcular total de páginas
                    if (dt.Rows.Count > 0 && dt.Columns.Contains("total_registros"))
                    {
                        int totalRegistros = Convert.ToInt32(dt.Rows[0]["total_registros"]);
                        totalPaginas = (int)Math.Ceiling(totalRegistros / (double)tamanioPagina);
                    }
                    else
                    {
                        totalPaginas = 1;
                    }



                    lblPagina.Text = $"Página {paginaActual} de {totalPaginas}";
                    btnAnterior.Enabled = paginaActual > 1;
                    btnSiguiente.Enabled = paginaActual < totalPaginas;
                }
                catch (SqlException sqlEx)
                {
                    MessageBox.Show($"Error SQL Server: {sqlEx.Message}", "Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error general: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CargarOrdenes()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand("sp_GetOrdenesdeVentasPorRango", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // ✅ Conversión correcta de fecha a 'yyyymmdd'
                    cmd.Parameters.AddWithValue("@p_fechaInicio", dtpInicio.Value.ToString("yyyyMMdd"));
                    cmd.Parameters.AddWithValue("@p_fechaFin", dtpFin.Value.ToString("yyyyMMdd"));

                    try
                    {
                        conn.Open();
                        DataTable dt = new DataTable();
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        da.Fill(dt);

                        dataGridView1.DataSource = dt;

                        // ✅ Agregar checkbox si no existe
                        if (!dataGridView1.Columns.Contains("Seleccionar"))
                        {
                            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
                            chk.Name = "Seleccionar";
                            chk.HeaderText = "✔";
                            chk.Width = 30;
                            dataGridView1.Columns.Insert(0, chk);
                        }

                        // 🔹 Si no tienes paginación, usar valor fijo
                        totalPaginas = 1;
                        lblPagina.Text = $"Página {paginaActual} de {totalPaginas}";
                        btnAnterior.Enabled = false;
                        btnSiguiente.Enabled = false;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        
        private async Task CargarOrdenesAsync()
        {
            // ✅ Validar fechas antes de ejecutar
            if (dtpFin.Value.Date < dtpInicio.Value.Date)
            {
                MessageBox.Show("La fecha final no puede ser menor que la fecha inicial.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionStringSql))
            using (SqlCommand cmd = new SqlCommand("sp_GetOrdenesdeVentasPorRango", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("@p_fechaInicio", dtpInicio.Value.Date);
                //cmd.Parameters.AddWithValue("@p_fechaFin", dtpFin.Value.Date);
                cmd.Parameters.AddWithValue("@p_fechaInicio", dtpInicio.Value.ToString("yyyyMMdd"));
                cmd.Parameters.AddWithValue("@p_fechaFin", dtpFin.Value.ToString("yyyyMMdd"));
                try
                {
                    await conn.OpenAsync();

                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        // Cargar los datos en segundo plano
                        await Task.Run(() => da.Fill(dt));
                    }


                    dataGridView1.DataSource = dt;



                    dataGridView1.AllowUserToAddRows = false;
                    dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dataGridView1.ReadOnly = false; // 🔓 habilita edición general
                    dataGridView1.EditMode = DataGridViewEditMode.EditOnEnter;

                    // ✅ Agregar checkbox solo si no existe
                    if (dataGridView1.Columns["Seleccionar"] == null)
                    {
                        DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn
                        {
                            Name = "Seleccionar",
                            HeaderText = "✔",
                            Width = 35,
                            TrueValue = true,
                            FalseValue = false,
                            ThreeState = false,
                            ReadOnly = false
                        };
                        dataGridView1.Columns.Insert(0, chk);
                    }

                    // 🔒 Solo el checkbox editable
                    foreach (DataGridViewColumn col in dataGridView1.Columns)
                        col.ReadOnly = col.Name != "Seleccionar";

                    // 🔄 Forzar confirmación inmediata del clic en checkbox
                    dataGridView1.CurrentCellDirtyStateChanged -= DataGridView1_CurrentCellDirtyStateChanged;
                    dataGridView1.CurrentCellDirtyStateChanged += DataGridView1_CurrentCellDirtyStateChanged;

                    // 📄 Calcular total de páginas
                    if (dt.Rows.Count > 0 && dt.Columns.Contains("total_registros"))
                    {
                        int totalRegistros = Convert.ToInt32(dt.Rows[0]["total_registros"]);
                        totalPaginas = (int)Math.Ceiling(totalRegistros / (double)tamanioPagina);
                    }
                    else
                    {
                        totalPaginas = 1;
                    }



           

             
                    lblPagina.Text = $"Página {paginaActual} de {totalPaginas}";
                    btnAnterior.Enabled = false;
                    btnSiguiente.Enabled = false;

                    // ⚠️ Mostrar mensaje si no hay resultados
                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No se encontraron órdenes en el rango de fechas seleccionado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (SqlException sqlEx)
                {
                    MessageBox.Show($"Error SQL Server: {sqlEx.Message}", "Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error general: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        
        }

        
        private async Task CargarPagosAsync()
        {
            DateTime fechaEmisionFin;
            DateTime fechaEmisionIni = dtpInicio.Value.Date;


            // ✅ Validar fechas antes de ejecutar
            if (dtpFin.Value.Date < dtpInicio.Value.Date)
            {
                MessageBox.Show("La fecha final no puede ser menor que la fecha inicial.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (cbempresa.SelectedValue == "0")
            {
                fechaEmisionFin = dtpFin.Value.Date.AddDays(1).AddHours(7).AddSeconds(-1); // más limpio: 23:59:59
            }
            else
            {
                fechaEmisionFin = dtpFin.Value.Date.AddDays(1).AddSeconds(-1);

            }

            using (SqlConnection conn = new SqlConnection(connectionStringSql))
            using (SqlCommand cmd = new SqlCommand("sp_obtener_pagos_de_facturas", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@empresa", cbempresa.SelectedValue);
                cmd.Parameters.AddWithValue("@fecha_inicio", fechaEmisionIni);
                cmd.Parameters.AddWithValue("@fecha_fin", fechaEmisionFin);

                try
                {
                    await conn.OpenAsync();

                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        // Cargar los datos en segundo plano
                        await Task.Run(() => da.Fill(dt));
                    }


                    dataGridView1.DataSource = dt;



                    dataGridView1.AllowUserToAddRows = false;
                    dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dataGridView1.ReadOnly = false; // 🔓 habilita edición general
                    dataGridView1.EditMode = DataGridViewEditMode.EditOnEnter;

                    // ✅ Agregar checkbox solo si no existe
                    if (dataGridView1.Columns["Seleccionar"] == null)
                    {
                        DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn
                        {
                            Name = "Seleccionar",
                            HeaderText = "✔",
                            Width = 35,
                            TrueValue = true,
                            FalseValue = false,
                            ThreeState = false,
                            ReadOnly = false
                        };
                        dataGridView1.Columns.Insert(0, chk);
                    }

                    // 🔒 Solo el checkbox editable
                    foreach (DataGridViewColumn col in dataGridView1.Columns)
                        col.ReadOnly = col.Name != "Seleccionar";

                    // 🔄 Forzar confirmación inmediata del clic en checkbox
                    dataGridView1.CurrentCellDirtyStateChanged -= DataGridView1_CurrentCellDirtyStateChanged;
                    dataGridView1.CurrentCellDirtyStateChanged += DataGridView1_CurrentCellDirtyStateChanged;

                    // 📄 Calcular total de páginas
                    if (dt.Rows.Count > 0 && dt.Columns.Contains("total_registros"))
                    {
                        int totalRegistros = Convert.ToInt32(dt.Rows[0]["total_registros"]);
                        totalPaginas = (int)Math.Ceiling(totalRegistros / (double)tamanioPagina);
                    }
                    else
                    {
                        totalPaginas = 1;
                    }






                    lblPagina.Text = $"Página {paginaActual} de {totalPaginas}";
                    btnAnterior.Enabled = false;
                    btnSiguiente.Enabled = false;

                    // ⚠️ Mostrar mensaje si no hay resultados
                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No se encontraron órdenes en el rango de fechas seleccionado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (SqlException sqlEx)
                {
                    MessageBox.Show($"Error SQL Server: {sqlEx.Message}", "Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error general: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }


       
        private async void btnSiguiente_Click_1(object sender, EventArgs e)
        {
            if (paginaActual >= totalPaginas) return; // Evita exceder el total

            paginaActual++;

            string tipoDoc = cbdocumentos.SelectedValue.ToString();

            try
            {
                if (tipoDoc == "0") // Facturas
                {
                    await CargarFacturasAsync();
                }
                else if (tipoDoc == "1") // Notas de crédito
                {
                    await CargarNotasCreditoAsync();
                }
                else // Otros documentos
                {
                    await CargarOrdenesAsync();
                }

                lblPagina.Text = $"Página {paginaActual} de {totalPaginas}";
                btnAnterior.Enabled = paginaActual > 1;
                btnSiguiente.Enabled = paginaActual < totalPaginas;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar página {paginaActual}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void btnAnterior_Click_1(object sender, EventArgs e)
        {
            if (paginaActual <= 1) return; // Evita decrementar por debajo de 1

            paginaActual--;

            string tipoDoc = cbdocumentos.SelectedValue.ToString();

            try
            {
                if (tipoDoc == "0") // Facturas
                {
                    await CargarFacturasAsync();
                }
                else if (tipoDoc == "1") // Notas de crédito
                {
                    await CargarNotasCreditoAsync();
                }
                else // Otros documentos (Órdenes, por ejemplo)
                {
                    await CargarOrdenesAsync();
                }

                lblPagina.Text = $"Página {paginaActual} de {totalPaginas}";
                btnAnterior.Enabled = paginaActual > 1;
                btnSiguiente.Enabled = paginaActual < totalPaginas;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar página {paginaActual}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            dgvpista.DataSource = null;
            dgvformapago.DataSource = null;
        }


        private void CargarResumen()
        {

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand("sp_ResumenFacturas", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@p_fecha_inicio", dtpInicio.Value.Date);
                    cmd.Parameters.AddWithValue("@p_fecha_fin", dtpFin.Value.Date);
                    cmd.Parameters.AddWithValue("@p_empresa", DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_cliente_nombre", DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_tipo_resumen", 6);
               

                    try
                    {
                        conn.Open();
                        DataTable dt = new DataTable();
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {

                            foreach (DataRow row in dt.Rows)
                            {

                                string tipo = row[0].ToString(); // Replace with actual column name

                                switch (tipo)
                                {
                                    case "TOTAL GENERAL":
                                        lblFactura.Text = row[4].ToString();
                                        break;
                                    case "FACTURAS NORMALES":
                                        lblfaczencillo.Text = row[4].ToString();
                                        break;
                                    case "FACTURAS ICG":
                                        lblfacICG.Text = row[4].ToString();
                                        break;

                                    default:
                                        lblfacnc.Text = row[4].ToString();
                                        break;
                                }

                            }

                        }

                          
                        
                        // lblFactura.Text = (string)dt.Rows[0]["total_registros"];

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }




        }


        private async Task CargarResumenSqlAsync(int tiporesumen)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionStringSql))
                using (SqlCommand cmd = new SqlCommand("sp_ResumenFacturas_", conn))
                {
                  //  DateTime fechaInicio = dtpInicio.Value.Date; // 00:00:00
                  //  DateTime fechaFin = dtpFin.Value.Date;       // 23:59:59 si fuera DATETIME
                    string fechaEmisionIni = dtpInicio.Value.Date.ToString("yyyy-MM-dd") + "T00:00:00";
                    string fechaEmisionFin = dtpFin.Value.Date.ToString("yyyy-MM-dd") + "T23:59:59";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_fecha_inicio", fechaEmisionIni);
                    cmd.Parameters.AddWithValue("@p_fecha_fin", fechaEmisionFin);
                    cmd.Parameters.AddWithValue("@p_empresa", DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_cliente_nombre", DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_tipo_resumen", tiporesumen);

                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (tiporesumen == 6) // resumen general
                        {
                            while (await reader.ReadAsync())
                            {
                                string categoria = reader.GetString(0);
                                string valor = reader.GetValue(4)?.ToString();

                                // Asignar a los labels según la categoría
                                if (categoria == "TOTAL GENERAL") lblFactura.Text = valor;
                                else if (categoria == "FACTURAS NORMALES") lblfaczencillo.Text = valor;
                                else if (categoria == "FACTURAS ICG") lblfacICG.Text = valor;
                                else if (categoria == "NOTAS CREDITO") lblfacnc.Text = valor;
                                else lblordenes.Text = valor; // otras categorías
                            }
                        }
                        else // resumen tipo tabla
                        {
                            DataTable tabla = new DataTable();
                            tabla.Load(reader);

                            // Asignar DataTable al DataGridView correspondiente
                            if (tiporesumen == 2) dgvformapago.DataSource = tabla;
                            else if (tiporesumen == 3) dgvpista.DataSource = tabla;
                            // Agregar más grids si hay más tipos
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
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
        private async void btnprocesar1_Click(object sender, EventArgs e)
        {
            try
            {
                
                string user = ConfigurationManager.AppSettings["User"];
                string password = ConfigurationManager.AppSettings["Password"]; // cuidado con exponer esto
                string bases = ConfigurationManager.AppSettings["Bases"];
                string servidor = ConfigurationManager.AppSettings["Servidor"];
                string clave = ConfigurationManager.AppSettings["Clave"];
                const string EMPRESA_ZENCILLO = "0";
                string empresa = this.cbempresa.SelectedValue?.ToString() == EMPRESA_ZENCILLO? "ZENCILLO": "ICG";

                    // 1️⃣ Crear el JArray con todas las facturas seleccionadas
                    JArray facturasArray = new JArray();


                

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    bool estaSeleccionado = row.Cells["Seleccionar"].Value != null &&
                                            Convert.ToBoolean(row.Cells["Seleccionar"].Value);

                    if (!estaSeleccionado) continue;

                    // Parse fecha
                    DateTime fechaDoc = DateTime.TryParse(row.Cells["fecha"].Value?.ToString(), out DateTime tempFecha)
                        ? tempFecha
                        : DateTime.Now;

                    string fechavencimiento = fechaDoc.AddDays(1).ToString("yyyy-MM-dd");

                    string cardcode = GenerarCardCode(row.Cells["idcliente"].Value?.ToString());
                    if (string.IsNullOrWhiteSpace(cardcode))
                        throw new Exception("Factura sin CardCode");

                    decimal doctotal = Convert.ToDecimal(row.Cells["valortotalfactura"].Value ?? 0);





                    // Cabecera
                    JObject cabecera = new JObject
            {
                {"DocDate", fechaDoc.ToString("yyyy-MM-dd")},
                {"DocDueDate", fechavencimiento},
                {"CardCode", cardcode},
                {"NumAtCard", row.Cells["numerofactura"].Value?.ToString()},
                {"DocTotal", doctotal},
                {"Comments","VENTAS"},
                {"JournalMemo","VENTAS"},
                {"Series", Convert.ToInt32(row.Cells["Series"].Value)},
                {"TaxDate", fechaDoc.ToString("yyyy-MM-dd")},
                {"FederalTaxID", row.Cells["idcliente"].Value?.ToString()},
                {"VatSum", doctotal},
                {"DocTotalSys", doctotal},
                {"U_NUM_AUTOR", row.Cells["numeroautorizacion"].Value?.ToString()},
                {"U_Exx_IP_Pago", "01"},
                {"U_Exx_IP_Pais", "593"},
                {"U_tipo_comprob", "18"},
                {"U_DOC_DECLARABLE", "N"},
                {"U_SER_EST", row.Cells["numerofactura"].Value?.ToString()?.Substring(0,3)},
                {"U_SER_PE", row.Cells["numerofactura"].Value?.ToString()?.Substring(3,3)},
                {"U_EXX_SISTEMA",empresa}
            };

                    // Detalles de factura
                    JArray lineas = new JArray();
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        using (MySqlCommand cmd = new MySqlCommand("sp_detalle_factura_cliente", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@p_idfactura", Convert.ToDecimal(row.Cells["idfactura"].Value ?? 0));
                            cmd.Parameters.AddWithValue("@empresa", cbempresa.SelectedValue);
                            cmd.Parameters.AddWithValue("@serie", row.Cells["codigocv"].Value?.ToString());

                            using (var reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    var qty = reader.GetDecimal("Quantity");
                                    var lineTotal = reader.GetDecimal("LineTotal");

                                    JObject linea = new JObject
                            {
                                {"ItemCode", reader.GetString("ItemCode")},
                                {"Quantity", qty},
                                {"Price", qty > 0 ? Math.Round(lineTotal / qty, 2) : 0},
                                {"VatGroup", reader.GetString("TaxCode")},
                                {"LineTotal", lineTotal},
                                {"U_EXX_STC", reader.GetInt32("U_EXX_STC")},
                                {"U_EXX_Placa", reader.GetString("U_EXX_Placa")},
                                {"WarehouseCode", reader.GetString("WarehouseCode")}
                            };
                                    lineas.Add(linea);
                                }
                            }
                        }
                    }

                    if (!lineas.Any())
                        throw new Exception($"La factura {row.Cells["numerofactura"].Value} no tiene líneas.");

                    cabecera.Add("DocumentLines", lineas);
                    facturasArray.Add(cabecera);




                  

                }

                if (!facturasArray.Any())
                {
                    MessageBox.Show("No hay facturas seleccionadas.");
                    return;
                }

                // 🔍 OPCIONAL: guardar JSON para debug
                File.WriteAllText("facturas_batch.json", facturasArray.ToString());



                // 2️⃣ Crear servicio SAP e invocar batch
                Login_ cl1 = new Login_
                {
                    url = servidor,
                    user = user,
                    bases = bases,
                    password = password
                };

                var service1 = new InvoiceServices(cl1);
                

                MessageBox.Show("Batch procesado. Ver consola/log.");
                LimpiarDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al procesar facturas: {ex.Message}");
            }
        }

        public static string GenerarCardCode(string identificacion)
        {
            if (string.IsNullOrWhiteSpace(identificacion))
                throw new ArgumentException("La identificación no puede estar vacía.");

            // Limpiar espacios y asegurarse que solo queden caracteres válidos
            identificacion = identificacion.Trim();

            // Tomar últimos 10 caracteres o rellenar con ceros a la izquierda si es menor



            string last10 = identificacion.Length >= 10
                     ? identificacion.Substring(0, 10)
                     : identificacion.PadRight(10, '0');

            // Concatenar prefijo "C"
            return "C" + last10;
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

        public string GrabarPagoRecibidos(cl_login cl, string sessionId, Cl_orct cabecera_, List<cl_PaymentInvoices> facturas_)
        {
            string postingUrl = cl.url + "/b1s/v1/IncomingPayments";
            JArray listinvoice = new JArray();
            JArray listcheck = new JArray();

            foreach (var item in facturas_)
            {
                JObject invoice = new JObject
                    {
                                    { "LineNum", 0 },
                                    { "DocEntry", item.DocEntry },
                                 //   {"DocNum", item.DocNum },
                                    {"SumApplied", item.SumApplied },
                                    {"AppliedFC", 0.0},
                                    {"AppliedSys", item.SumApplied},
                                    {"DocRate", 0.0 },
                                    {"DocLine", 0 },
                                    {"InvoiceType","it_Invoice" },
                                    {"DiscountPercent", 0.0 },
                                    {"PaidSum", 0.0 },
                                    {"InstallmentId", 1 },

                    };
                listinvoice.Add(invoice);
            }
            JObject cabecera = new JObject
                {   {"DocType","rCustomer"},
                    {"DocDate",cabecera_.DocDate},
                    {"CardCode", cabecera_.CardCode},
                    {"CashAccount", cabecera_.CashAccount },
                    {"DocCurrency", "USD" },
                    {"CashSum", cabecera_.CashSum },
                  //  {"CheckAccount", null},
                    {"TransferAccount", null },
                    {"TransferSum", 0.0 },
                    {"TransferDate", null },
                    {"TransferReference", null },
                    {"LocalCurrency", "tNO" },
                    {"DocRate", 0.0 },
                    {"Reference1","zencillo" },
                    {"Reference2", null},
                    {"CounterReference", null },
                    {"Remarks", null },
                    {"ApplyVAT", "tNO" },
                    {"TaxDate",cabecera_.TaxDate },
                    {"Series", cabecera_.Series },
              
              //       new JProperty("PaymentInvoices", new JArray())
            
                };
            //cabecera.Add("PaymentChecks", listcheck);
            //if (listinvoice.Count > 0)
            //{
            //    cabecera.Add("PaymentInvoices", listinvoice);
            //}
            cabecera.Add("PaymentInvoices", listinvoice);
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

                        Console.WriteLine(string.Format("Pagos Recibidos added successfully with DocEntry = {0} and DocNum = {1}", docEntry, docNum));
                        return docEntry.ToString();
                    }
                    else
                    {
                        Console.WriteLine("Failed to add Pagos Recibidos. Status code: " + response.StatusCode);
                        return "0";
                    }
                }


            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while adding the Pagos Recibidos: " + ex.Message);
                return "0";

            }

        }

        public string GrabarPagoRecibidosCreditCard(cl_login cl, string sessionId, Cl_orct cabecera_
            , List<cl_PaymentInvoices> facturas_
            , List<CL_PaymentCreditCard> CreditCard_
            )
        {
            string postingUrl = cl.url + "/b1s/v1/IncomingPayments";
            JArray listinvoice = new JArray();
            JArray listcheck = new JArray();
            JArray listCreditcard = new JArray();

            foreach (var citem in CreditCard_)
            {
                JObject lCreditcard = new JObject
                {   {"CreditCard" , citem.CreditCard }, // Visa, Mastercard, etc. (según tu configuración SAP)
                    {"CreditAcct" , citem.CreditAcct },
                    {"CreditCardNumber" , citem.CreditCardNumber },
                    {"CardValidUntil" , citem.CardValidUntil },
                    {"VoucherNum" , citem.VoucherNum },
                    {"CreditSum" , citem.CreditSum  },
                
                  /*  {"UCxsNumVoucher",citem.UNumVoucher },
                    {"UCxsAutVoucher",citem.UCxsAutVoucher },
                    {"UCxsNumLote", citem.UCxsNumLote },*/
                   
                };
                listCreditcard.Add(lCreditcard);
            }
            
            foreach (var item in facturas_)
            {
                JObject invoice = new JObject
                    {
                                    { "LineNum", 0 },
                                    { "DocEntry", item.DocEntry },
                                    {"SumApplied", item.SumApplied },
                                    {"AppliedFC", 0.0},
                                    {"AppliedSys", item.SumApplied},
                                    {"DocRate", 0.0 },
                                    {"DocLine", 0 },
                                    {"InvoiceType","it_Invoice" },
                                    {"DiscountPercent", 0.0 },
                                    {"PaidSum", 0.0 },
                                    {"InstallmentId", 1 },

                    };
                listinvoice.Add(invoice);
            }



            JObject cabecera = new JObject
                {   {"DocType","rCustomer"},
                    {"DocDate",cabecera_.DocDate},
                    {"CardCode", cabecera_.CardCode},
                    {"CashAccount", cabecera_.CashAccount },
                    {"DocCurrency", "USD" },
                    {"CashSum", cabecera_.CashSum },
                  //  {"CheckAccount", null},
                    {"TransferAccount", null },
                    {"TransferSum", 0.0 },
                    {"TransferDate", null },
                    {"TransferReference", null },
                    {"LocalCurrency", "tNO" },
                    {"DocRate", 0.0 },
                    {"Reference1","zencillo" },
                    {"Reference2", null},
                    {"CounterReference", null },
                    {"Remarks", null },
                    {"ApplyVAT", "tNO" },
                    {"TaxDate",cabecera_.TaxDate },
                    {"Series", cabecera_.Series },
              
              //       new JProperty("PaymentInvoices", new JArray())
            
                };
            cabecera.Add("PaymentCreditCards", listCreditcard);
            cabecera.Add("PaymentInvoices", listinvoice);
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

                        Console.WriteLine(string.Format("Pagos Recibidos added successfully with DocEntry = {0} and DocNum = {1}", docEntry, docNum));
                        return docEntry.ToString();
                    }
                    else
                    {
                        Console.WriteLine("Failed to add Pagos Recibidos. Status code: " + response.StatusCode);
                        return "0";
                    }
                }


            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while adding the Pagos Recibidos: " + ex.Message);
                return "0";

            }

        }


        private async void btnprocesar_Click_1(object sender, EventArgs e)
        {
            try
            {
                await ProcesarDocumentosAsync();
               



            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error general: {ex.Message}");
            }
        }

        //public async Task<int> CrearNotaCredito(int docEntryFactura)
        //{
        //    var factura = await ObtenerFactura(docEntryFactura);

        //    var lineas = new List<object>();

        //    foreach (var linea in factura.DocumentLines)
        //    {
        //        lineas.Add(new
        //        {
        //            BaseType = 13,
        //            BaseEntry = docEntryFactura,
        //            BaseLine = linea.LineNum,
        //            Quantity = linea.Quantity
        //        });
        //    }

        //    var credit = new
        //    {
        //        CardCode = factura.CardCode,
        //        DocDate = DateTime.Now.ToString("yyyy-MM-dd"),
        //        Comments = "NC generada por integración",
        //        DocumentLines = lineas
        //    };

        //    var content = new StringContent(
        //        JsonConvert.SerializeObject(credit),
        //        Encoding.UTF8,
        //        "application/json"
        //    );

        //    var response = await client.PostAsync("/b1s/v1/CreditNotes", content);

        //    var result = await response.Content.ReadAsStringAsync();

        //    dynamic obj = JsonConvert.DeserializeObject(result);

        //    return obj.DocEntry;
        //}

        private async Task ProcesarDocumentosAsync()
        {
            string user = ConfigurationManager.AppSettings["User"];
            string password = ConfigurationManager.AppSettings["Password"];
            string bases = ConfigurationManager.AppSettings["Bases"];
            string servidor = ConfigurationManager.AppSettings["Servidor"];
            const string EMPRESA_ZENCILLO = "0";

            string empresa = this.cbempresa.SelectedValue?.ToString() == EMPRESA_ZENCILLO ? "ZENCILLO" : "ICG";

            switch (cbdocumentos.SelectedValue?.ToString())
            {
                case "0":
                    await ProcesarFacturasAsync_(servidor, user, password, bases, empresa);



                 //   Application.Exit();
                    break;

                case "1":
                    await ProcesarNotasCreditoAsync(servidor, user, password, bases, empresa);
                    Application.Exit();
                    break;

                case "2":
                    await ProcesarOrdenesAsync(servidor, user, password, bases, empresa);
                 //   Application.Exit();
                    break;
                case "3":
                    await ProcesarPagosAsync_ParaleloControlado(servidor, user, password, bases);
                    break;
                case "4":
                    await EliminarPagosAsync_ParaleloControlado(servidor, user, password, bases);
                    break;
                default:
                    await ProcesarNotasCreditoparalelo(servidor, user, password, bases, empresa);
                    break;
            }

            LimpiarDataGridView();
        }

        // ============================================
        // 🧾 FACTURAS
        // ============================================

        private string SubstringSafe(object value, int start, int length)
        {
            var s = value?.ToString();
            return !string.IsNullOrEmpty(s) && s.Length >= start + length
                ? s.Substring(start, length)
                : "";
        }

        private async Task ProcesarFacturasAsync(
    string servidor,
    string user,
    string password,
    string bases,
    string empresa)
        {
            // =========================
            // UI INICIAL
            // =========================
            progressBarFacturas.Visible = true;
            progressBarFacturas.Style = ProgressBarStyle.Blocks;
            progressBarFacturas.Value = 0;
            lblProgresoFacturas.Visible = true;

            var errores = new List<string>();
            var facturas = new JArray();

            int empresaInt = empresa == "ICG" ? 1 : 0;

            // =========================
            // VALIDAR SELECCIÓN
            // =========================
            var filasSeleccionadas = dataGridView1.Rows
                .Cast<DataGridViewRow>()
                .Where(r => r.Cells["Seleccionar"].Value is bool b && b)
                .ToList();

            if (!filasSeleccionadas.Any())
            {
                MessageBox.Show("No hay facturas seleccionadas.");
                progressBarFacturas.Visible = false;
                lblProgresoFacturas.Visible = false;
                return;
            }

            progressBarFacturas.Maximum = filasSeleccionadas.Count;

            // =========================
            // ARMADO DE FACTURAS
            // =========================
            SemaphoreSlim sqlSemaphore = new SemaphoreSlim(4);
            int procesadas = 0;

            try
            {
                var tareasArmado = filasSeleccionadas.Select(async row =>
                {
                    await sqlSemaphore.WaitAsync();

                    try
                    {
                        DateTime fechaDoc = DateTime.TryParse(
                            row.Cells["fecha"].Value?.ToString(),
                            out var f) ? f : DateTime.Now;

                        string cardCode = GenerarCardCode(
                            row.Cells["idcliente"].Value?.ToString());

                        if (string.IsNullOrWhiteSpace(cardCode))
                            throw new Exception("Factura sin CardCode");

                        decimal docTotal = Convert.ToDecimal(row.Cells["valortotalfactura"].Value ?? 0);

                        JObject factura = new JObject
                        {
                            ["DocDate"] = DateTime.Now.ToString("yyyyMMdd"),
                            ["DocDueDate"] = DateTime.Now.AddDays(1).ToString("yyyyMMdd"),
                            ["TaxDate"] = fechaDoc,
                            ["CardCode"] = cardCode,
                            ["NumAtCard"] = row.Cells["numerofactura"].Value?.ToString(),
                            ["Series"] = Convert.ToInt32(row.Cells["Series"].Value),
                            ["Comments"] = "VENTAS",
                            ["JournalMemo"] = "VENTAS",
                            ["U_Exx_IP_Pago"] = "01",
                            ["U_tipo_comprob"] = "18",
                            ["U_NUM_AUTOR"] = row.Cells["numeroautorizacion"].Value?.ToString(),
                            ["FederalTaxID"] = row.Cells["idcliente"].Value?.ToString(),
                            ["U_EXX_SISTEMA"] = empresa,
                            ["U_EXX_PV"] = row.Cells["codigocv"].Value?.ToString(),
                            ["DocTotal"] = docTotal,

                            ["U_SER_EST"] = SubstringSafe(row.Cells["numerofactura"].Value, 0, 3),
                            ["U_SER_PE"] = SubstringSafe(row.Cells["numerofactura"].Value, 3, 3),


                            ["U_DOC_DECLARABLE"] = "S",
                            ["FolioPrefixString"] = "FV",
                            ["FolioNumber"] = row.Cells["folio"].Value?.ToString(),
                            ["PaymentType"] = row.Cells["formapago"].Value?.ToString() ?? "Efectivo"
                            ,
                            ["DocumentLines"] = await ObtenerDetalleFacturaSqlAsync(
                                Convert.ToInt32(row.Cells["idfactura"].Value),
                                row.Cells["codigocv"].Value?.ToString())
                        };

                        lock (facturas)
                        {
                            facturas.Add(factura);
                        }
                    }
                    catch (Exception ex)
                    {
                        lock (errores)
                        {
                            errores.Add(ex.Message);
                        }
                    }
                    finally
                    {
                        int actual = Interlocked.Increment(ref procesadas);

                        if (!IsDisposed && IsHandleCreated)
                        {
                            BeginInvoke((Action)(() =>
                            {
                                progressBarFacturas.Value = actual;
                            }));
                        }

                        sqlSemaphore.Release();
                    }
                });

                await Task.WhenAll(tareasArmado);
            }
            finally
            {
                sqlSemaphore.Dispose();
            }

            if (!facturas.Any())
            {
                MessageBox.Show("No hay facturas válidas.");
                progressBarFacturas.Visible = false;
                lblProgresoFacturas.Visible = false;
                return;
            }

            // =========================
            // ENVÍO A SAP
            // =========================
            lblProgresoFacturas.Text = "Enviando facturas a SAP...";
            progressBarFacturas.Style = ProgressBarStyle.Marquee;

            var login = new Login_
            {
                url = servidor,
                user = user,
                password = password,
                bases = bases
            };

            var service = new InvoiceServices(login);

            try
            {
                await service.ProcesarFacturasAsync(facturas, empresa);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error enviando facturas a SAP:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // =========================
            // WORKER DE PAGOS (ESPERADO)
            // =========================
            lblProgresoFacturas.Text = "Procesando pagos pendientes...";
            progressBarFacturas.Style = ProgressBarStyle.Marquee;

            _pagosCts?.Cancel();
            _pagosCts = new CancellationTokenSource();

            ResultadoPagos resultadoPagos = null;

            try
            {
                resultadoPagos =
                    await service.WorkerPagosAsync(empresaInt, _pagosCts.Token);
            }
            catch (OperationCanceledException)
            {
                resultadoPagos = new ResultadoPagos { Procesados = 0, Errores = 0 };
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error procesando pagos:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            finally
            {
                if (!IsDisposed && IsHandleCreated)
                {
                    BeginInvoke((Action)(() =>
                    {
                        progressBarFacturas.Visible = false;
                        progressBarFacturas.Style = ProgressBarStyle.Blocks;
                        lblProgresoFacturas.Visible = false;
                    }));
                }
            }

            // =========================
            // MENSAJE FINAL
            // =========================
            string mensajeFinal;

            if (resultadoPagos != null && resultadoPagos.Errores > 0)
            {
                mensajeFinal =
                    "Proceso finalizado con observaciones.\n\n" +
                    $"• Pagos procesados: {resultadoPagos.Procesados}\n" +
                    $"• Errores en pagos: {resultadoPagos.Errores}";
            }
            else
            {
                mensajeFinal =
                    "✅ Proceso finalizado correctamente.\n\n" +
                    $"• Pagos procesados: {resultadoPagos?.Procesados ?? 0}\n" +
                    "• Estado: Completado";
            }

            MessageBox.Show(
                mensajeFinal,
                "Resultado del proceso",
                MessageBoxButtons.OK,
                resultadoPagos != null && resultadoPagos.Errores > 0
                    ? MessageBoxIcon.Warning
                    : MessageBoxIcon.Information
            );
        }


        private async Task ProcesarFacturasAsync_(
    string servidor,
    string user,
    string password,
    string bases,
    string empresa)
        {
            // =========================
            // UI INICIAL
            // =========================
            progressBarFacturas.Visible = true;
            progressBarFacturas.Style = ProgressBarStyle.Blocks;
            progressBarFacturas.Value = 0;
            lblProgresoFacturas.Visible = true;

            var errores = new List<string>();
            var facturas = new JArray();
            int empresaInt = empresa == "ICG" ? 1 : 0;

            // =========================
            // VALIDAR SELECCIÓN
            // =========================
            var filasSeleccionadas = dataGridView1.Rows
                .Cast<DataGridViewRow>()
                .Where(r => r.Cells["Seleccionar"].Value is bool b && b)
                .ToList();

            if (!filasSeleccionadas.Any())
            {
                MessageBox.Show("No hay facturas seleccionadas.");
                progressBarFacturas.Visible = false;
                lblProgresoFacturas.Visible = false;
                return;
            }

            progressBarFacturas.Maximum = filasSeleccionadas.Count;

            // =========================
            // ARMADO DE FACTURAS
            // =========================
            SemaphoreSlim sqlSemaphore = new SemaphoreSlim(4);
            int procesadas = 0;

            try
            {
                var tareasArmado = filasSeleccionadas.Select(async row =>
                {
                    await sqlSemaphore.WaitAsync();

                    try
                    {
                        DateTime fechaDoc = DateTime.TryParse(
                            row.Cells["fecha"].Value?.ToString(),
                            out var f) ? f : DateTime.Now;

                        string cardCode = GenerarCardCode(
                            row.Cells["idcliente"].Value?.ToString());

                        if (string.IsNullOrWhiteSpace(cardCode))
                            throw new Exception("Factura sin CardCode");

                        decimal docTotal = Convert.ToDecimal(row.Cells["valortotalfactura"].Value ?? 0);

                        JObject factura = new JObject
                        {
                            ["DocDate"] = fechaDoc,
                            ["DocDueDate"] = DateTime.Now.AddDays(1).ToString("yyyyMMdd"),
                            ["TaxDate"] = fechaDoc,
                            ["CardCode"] = cardCode,
                            ["NumAtCard"] = row.Cells["numerofactura"].Value?.ToString(),
                            ["Series"] = Convert.ToInt32(row.Cells["Series"].Value),
                            ["Comments"] = "VENTAS",
                            ["JournalMemo"] = "VENTAS",
                            ["U_Exx_IP_Pago"] = "01",
                            ["U_tipo_comprob"] = "18",
                            ["U_NUM_AUTOR"] = row.Cells["numeroautorizacion"].Value?.ToString(),
                            ["FederalTaxID"] = row.Cells["idcliente"].Value?.ToString(),
                            ["U_EXX_SISTEMA"] = empresa,
                            ["U_EXX_PV"] = row.Cells["codigocv"].Value?.ToString(),
                            ["DocTotal"] = docTotal,
                            ["U_SER_EST"] = SubstringSafe(row.Cells["numerofactura"].Value, 0, 3),
                            ["U_SER_PE"] = SubstringSafe(row.Cells["numerofactura"].Value, 3, 3),
                            ["U_DOC_DECLARABLE"] = "S",
                            ["FolioPrefixString"] = "FV",
                            ["FolioNumber"] = row.Cells["folio"].Value?.ToString(),
                            ["PaymentType"] = row.Cells["formapago"].Value?.ToString() ?? "Efectivo",
                            // =========================
                            // OBTENER DETALLE CON BOM VIA SERVICE LAYER
                            // =========================
                            ["DocumentLines"] = await ObtenerDetalleFacturaAsync_(
                                Convert.ToInt32(row.Cells["idfactura"].Value),
                                row.Cells["codigocv"].Value?.ToString(), empresaInt)
                             
                        };

                        lock (facturas)
                        {
                            facturas.Add(factura);
                        }
                    }
                    catch (Exception ex)
                    {
                        lock (errores)
                        {
                            errores.Add(ex.Message);
                        }
                    }
                    finally
                    {
                        int actual = Interlocked.Increment(ref procesadas);
                        if (!IsDisposed && IsHandleCreated)
                        {
                            BeginInvoke((Action)(() =>
                            {
                                progressBarFacturas.Value = actual;
                            }));
                        }

                        sqlSemaphore.Release();
                    }
                });

                await Task.WhenAll(tareasArmado);
            }
            finally
            {
                sqlSemaphore.Dispose();
            }

            if (!facturas.Any())
            {
                MessageBox.Show("No hay facturas válidas.");
                progressBarFacturas.Visible = false;
                lblProgresoFacturas.Visible = false;
                return;
            }

            // =========================
            // ENVÍO A SAP
            // =========================
            lblProgresoFacturas.Text = "Enviando facturas a SAP...";
            progressBarFacturas.Style = ProgressBarStyle.Marquee;

            var login = new Login_
            {
                url = servidor,
                user = user,
                password = password,
                bases = bases
            };

            var service = new InvoiceServices(login);

            try
            {
                await service.ProcesarFacturasAsync(facturas, empresa);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error enviando facturas a SAP:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // =========================
            // WORKER DE PAGOS (ESPERADO)
            // =========================
            lblProgresoFacturas.Text = "Procesando pagos pendientes...";
            progressBarFacturas.Style = ProgressBarStyle.Marquee;

            _pagosCts?.Cancel();
            _pagosCts = new CancellationTokenSource();

            ResultadoPagos resultadoPagos = null;

            try
            {
                resultadoPagos =
                    await service.WorkerPagosAsync(empresaInt, _pagosCts.Token);
            }
            catch (OperationCanceledException)
            {
                resultadoPagos = new ResultadoPagos { Procesados = 0, Errores = 0 };
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error procesando pagos:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            finally
            {
                if (!IsDisposed && IsHandleCreated)
                {
                    BeginInvoke((Action)(() =>
                    {
                        progressBarFacturas.Visible = false;
                        progressBarFacturas.Style = ProgressBarStyle.Blocks;
                        lblProgresoFacturas.Visible = false;
                    }));
                }
            }

            // =========================
            // MENSAJE FINAL
            // =========================
            string mensajeFinal;

            if (resultadoPagos != null && resultadoPagos.Errores > 0)
            {
                mensajeFinal =
                    "Proceso finalizado con observaciones.\n\n" +
                    $"• Pagos procesados: {resultadoPagos.Procesados}\n" +
                    $"• Errores en pagos: {resultadoPagos.Errores}";
            }
            else
            {
                mensajeFinal =
                    "✅ Proceso finalizado correctamente.\n\n" +
                    $"• Pagos procesados: {resultadoPagos?.Procesados ?? 0}\n" +
                    "• Estado: Completado";
            }

            MessageBox.Show(
                mensajeFinal,
                "Resultado del proceso",
                MessageBoxButtons.OK,
                resultadoPagos != null && resultadoPagos.Errores > 0
                    ? MessageBoxIcon.Warning
                    : MessageBoxIcon.Information
            );
        }


        private async Task<JArray> ObtenerDetalleFacturaAsync000_(int idFactura, object serie,int empresa)
        {
            JArray detalles = new JArray();

            using (var conn = new SqlConnection(connectionStringSql))
            {
                await conn.OpenAsync();

                using (var cmd = new SqlCommand("sp_detalle_factura_cliente", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_idfactura", idFactura);
                    cmd.Parameters.AddWithValue("@empresa", empresa);
                    cmd.Parameters.AddWithValue("@serie", serie ?? DBNull.Value);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            string itemCode = reader["ItemCode"].ToString();
                            decimal cantidad = Convert.ToDecimal(reader["Quantity"]);

                            var login = new Login_
                            {
                                url = serviceLayerUrl_,
                                user = usersap_,
                                password = passwordsap_,
                                bases = companydb_
                            };

                      //      var service = new InvoiceServices(login);

                            
                            string sessionId = await ObtenerSessionIdAsync(serviceLayerUrl_, usersap_, passwordsap_, companydb_);
                            bool esBOM = await EsBOMVentaAsync("P12345", sessionId);

                            //bool esBOMVenta = await EsBOMVentaAsync(itemCode);

                            if (esBOM)
                            {
                                var detalleBOM = await ObtenerDetalleBOMServiceLayerAsync(itemCode, cantidad);
                                foreach (var lineaBOM in detalleBOM)
                                    detalles.Add(lineaBOM);
                            }
                            else
                            {
                                JObject linea = new JObject
                                {
                                    ["ItemCode"] = itemCode,
                                    ["Quantity"] = cantidad,
                                    ["Price"] = Convert.ToDecimal(reader["UnitPrice"]),
                                    ["LineTotal"] = Convert.ToDecimal(reader["LineTotal"]),
                                    ["WarehouseCode"] = reader["WarehouseCode"].ToString(),
                                    ["VatGroup"] = reader["TaxCode"].ToString(),
                                    ["U_EXX_Placa"] = reader["U_EXX_Placa"].ToString(),
                                    ["CostingCode"] = reader["OcrCode"].ToString(),
                                    ["CostingCode2"] = reader["OcrCode2"].ToString(),
                                    ["U_EXX_ESTA"] = reader["OcrCode"].ToString(),
                                    ["U_EXX_STC"] = reader["U_EXX_STC"].ToString(),
                                    ["U_EXX_TURNO"] = reader["turno"].ToString(),
                                    ["U_EXX_CONS"] = reader["idfactura"].ToString()
                                };
                                detalles.Add(linea);
                            }
                        }
                    }
                }
            }

            return detalles;
        }


        private async Task<JArray> ObtenerDetalleFacturaAsync0003_(int idFactura, object serie, int empresa)
        {
            JArray detalles = new JArray();
            var login = new Login_
            {
                url = "https://192.168.11.254:50000",
                user = usersap_,
                password = passwordsap_,
                bases = companydb_
            };
            using (var conn = new SqlConnection(connectionStringSql))
            {
                await conn.OpenAsync();

                using (var cmd = new SqlCommand("sp_detalle_factura_cliente", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_idfactura", idFactura);
                    cmd.Parameters.AddWithValue("@empresa", empresa);
                    cmd.Parameters.AddWithValue("@serie", serie ?? DBNull.Value);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                       
                        var service = new InvoiceServices(login);
                        string sessionId = service.ObtenerSession();
                        if (string.IsNullOrEmpty(sessionId))
                        {
                            Console.WriteLine("❌ Error: No se pudo iniciar sesión en SAP.");
                            return detalles; // 🔹 CORREGIDO
                        }

                        

                        while (await reader.ReadAsync())
                        {
                            string itemCode = reader["ItemCode"].ToString();
                            decimal cantidad = Convert.ToDecimal(reader["Quantity"]);

                            bool esBOM = await service.EsBOMVentaAsync(itemCode, sessionId);

                            if (esBOM)
                            {
                                var detalleBOM = await service.ObtenerDetalleBOMServiceLayerAsync(itemCode, cantidad, sessionId);
                                foreach (var lineaBOM in detalleBOM)
                                    detalles.Add(lineaBOM);
                            }
                            else
                            {
                                JObject linea = new JObject
                                {
                                    ["ItemCode"] = itemCode,
                                    ["Quantity"] = cantidad,
                                    ["Price"] = Convert.ToDecimal(reader["UnitPrice"]),
                                    ["LineTotal"] = Convert.ToDecimal(reader["LineTotal"]),
                                    ["WarehouseCode"] = reader["WarehouseCode"].ToString(),
                                    ["VatGroup"] = reader["TaxCode"].ToString(),
                                    ["U_EXX_Placa"] = reader["U_EXX_Placa"].ToString(),
                                    ["CostingCode"] = reader["OcrCode"].ToString(),
                                    ["CostingCode2"] = reader["OcrCode2"].ToString(),
                                    ["U_EXX_ESTA"] = reader["OcrCode"].ToString(),
                                    ["U_EXX_STC"] = reader["U_EXX_STC"].ToString(),
                                    ["U_EXX_TURNO"] = reader["turno"].ToString(),
                                    ["U_EXX_CONS"] = reader["idfactura"].ToString()
                                };
                                detalles.Add(linea);
                            }
                        }

                        // Cerrar sesión SAP
                        // _conexion.cl_logout(login,sessionId);
                    }
                }
            }

            return detalles;
        }

        private async Task<JArray> ObtenerDetalleFacturaAsync_(
       int idFactura,
       object serie,
       int empresa)
        {
            JArray detalles = new JArray();

            using (var conn = new SqlConnection(connectionStringSql))
            {
                await conn.OpenAsync();

                using (var cmd = new SqlCommand("sp_detalle_factura_cliente", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_idfactura", idFactura);
                    cmd.Parameters.AddWithValue("@empresa", empresa);
                    cmd.Parameters.AddWithValue("@serie", serie ?? DBNull.Value);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        var login = new Login_
                        {
                            url = "https://192.168.11.254:50000",
                            user = usersap_,
                            password = passwordsap_,
                            bases = companydb_
                        };

                        var service = new InvoiceServices(login);
                        string sessionId = service.ObtenerSession();

                        if (string.IsNullOrEmpty(sessionId))
                            throw new Exception("❌ No se pudo iniciar sesión en SAP");

                        try
                        {
                            while (await reader.ReadAsync())
                            {
                                string itemCode = reader["ItemCode"].ToString();
                                decimal cantidadFactura = Convert.ToDecimal(reader["Quantity"]);
                                string warehousePadre = reader["WarehouseCode"].ToString();
                                string sucursal = reader["OcrCode"].ToString();
                                string departamento = reader["OcrCode2"].ToString();
                                decimal preciofactura = Convert.ToDecimal(reader["UnitPrice"]);
                                var hijosBOM = await ObtenerHijosBOMAsync(
                                    itemCode,
                                    cantidadFactura,
                                    warehousePadre,
                                    sessionId,sucursal,departamento,preciofactura
                                );

                                if (hijosBOM.Count > 0)
                                {
                                    // 🔵 AGREGAR PADRE BOM
                                    detalles.Add(new JObject
                                    {
                                        ["ItemCode"] = itemCode,
                                        ["Quantity"] = cantidadFactura,
                                        ["Price"] = Convert.ToDecimal(reader["UnitPrice"]),
                                        ["LineTotal"] = Convert.ToDecimal(reader["LineTotal"]),
                                        ["WarehouseCode"] = warehousePadre,
                                        ["VatGroup"] = reader["TaxCode"].ToString(),
                                        ["CostingCode"] = reader["OcrCode"].ToString(),
                                        ["CostingCode2"] = reader["OcrCode2"].ToString(),
                                        ["U_EXX_ESTA"] = reader["OcrCode"].ToString(),
                                        ["U_EXX_STC"] = reader["U_EXX_STC"].ToString(),
                                        ["U_EXX_TURNO"] = reader["turno"].ToString(),
                                        ["U_EXX_CONS"] = reader["idfactura"].ToString(),
                                        ["TreeType"] = "iSalesTree"
                                    });

                                    // 🟢 AGREGAR HIJOS
                                    foreach (var hijo in hijosBOM)
                                    {
                                        hijo["TreeType"] = "iIngredient";
                                        detalles.Add(hijo);
                                    }
                                }
                                else
                                {
                                    // Ítem normal
                                    detalles.Add(new JObject
                                    {
                                        ["ItemCode"] = itemCode,
                                        ["Quantity"] = cantidadFactura,
                                        ["Price"] = Convert.ToDecimal(reader["UnitPrice"]),
                                        ["LineTotal"] = Convert.ToDecimal(reader["LineTotal"]),
                                        ["WarehouseCode"] = warehousePadre,
                                        ["VatGroup"] = reader["TaxCode"].ToString(),
                                        ["CostingCode"] = reader["OcrCode"].ToString(),
                                        ["CostingCode2"] = reader["OcrCode2"].ToString(),
                                        ["U_EXX_ESTA"] = reader["OcrCode"].ToString(),
                                        ["U_EXX_STC"] = reader["U_EXX_STC"].ToString(),
                                        ["U_EXX_TURNO"] = reader["turno"].ToString(),
                                        ["U_EXX_CONS"] = reader["idfactura"].ToString()
                                    });
                                }
                            }


                        }
                        finally
                        {
                            service.CerrarSession();
                        }
                    }
                }
            }

            return detalles;
        }



        //------------------------

        private async Task<List<JObject>> ObtenerHijosBOMAsync(
    string itemCode,
    decimal cantidadPadre,
    string warehousePadre,
    string sessionId,
    string sucursal,
    string departamento,
    decimal preciohijo
            )
        {
            var lista = new List<JObject>();

            try
            {
                string url = $"https://192.168.11.254:50000/b1s/v1/ProductTrees('{itemCode}')";

                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";
                request.ContentType = "application/json";
                request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
                request.ServerCertificateValidationCallback += (s, c, ch, ssl) => true;

                using (var response = await request.GetResponseAsync())
                using (var stream = response.GetResponseStream())
                using (var reader = new StreamReader(stream))
                {
                    string json = await reader.ReadToEndAsync();
                    var obj = JObject.Parse(json);

                    var lineas = obj["ProductTreeLines"] as JArray;

                    if (lineas == null || lineas.Count == 0)
                        return lista;

                    foreach (var linea in lineas)
                    {
                        decimal cantidadHijo =
                            Convert.ToDecimal(linea["Quantity"]) * cantidadPadre;
                        decimal preciounitario = Convert.ToDecimal(linea["Price"]) ;
                        lista.Add(new JObject
                        {
                            ["ItemCode"] = linea["ItemCode"]?.ToString(),
                            ["Quantity"] = cantidadHijo,
                            ["WarehouseCode"] = warehousePadre, // 👈 mismo almacén del padre
                            ["CostingCode"] = sucursal,
                            ["CostingCode2"] =departamento,
                            ["Price"] = preciounitario,
                        });
                    }
                }
            }
            catch
            {
                // Si no existe ProductTree, no es BOM
            }

            return lista;
        }




        // --------------------------------------------

        private async Task<string> ObtenerSessionIdAsync(string serviceLayerUrl, string user, string password, string companyDB)
        {
            string loginUrl = $"{serviceLayerUrl}/Login";
            var loginData = new
            {
                UserName = user,
                Password = password,
                CompanyDB = companyDB
            };

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(loginUrl);
            request.Method = "POST";
            request.ContentType = "application/json";
            request.Accept = "application/json";
            request.ServerCertificateValidationCallback += (s, cert, chain, errors) => true;

            using (var streamWriter = new StreamWriter(await request.GetRequestStreamAsync()))
            {
                await streamWriter.WriteAsync(JsonConvert.SerializeObject(loginData));
            }

            using (var response = (HttpWebResponse)await request.GetResponseAsync())
            using (var reader = new StreamReader(response.GetResponseStream()))
            {
                string result = await reader.ReadToEndAsync();
                var obj = JObject.Parse(result);
                string sessionId = obj["SessionId"]?.ToString();
                return sessionId;
            }
        }

        private async Task<bool> EsBOMVentaAsync(string itemCode, string sessionId)
        {
            string url = $"{serviceLayerUrl_}/Items('{itemCode}')";
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.Accept = "application/json";
            request.KeepAlive = true;
            request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
            request.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;

            try
            {
                using (var response = (HttpWebResponse)await request.GetResponseAsync())
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    string json = await reader.ReadToEndAsync();
                    var obj = JObject.Parse(json);
                    return obj["ItemType"]?.ToString() == "iSalesBOM";
                }
            }
            catch
            {
                return false;
            }
        }


        private async Task<bool> EsBOMVentaAsync00(string itemCode)
        {




            string url = $"{serviceLayerUrl_}/Items('{itemCode}')";
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.ASCII.GetBytes($"{usersap_}:{passwordsap_}")));

                var response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode) return false;

                var json = await response.Content.ReadAsStringAsync();
                var obj = JObject.Parse(json);

                return obj["ItemType"]?.ToString() == "iSalesBOM";
            }
        }

        // --------------------------------------------

        private async Task<JArray> ObtenerDetalleBOMServiceLayerAsync(string itemCode, decimal cantidadFactura)
        {
            JArray detalleBOM = new JArray();
            string url = $"{serviceLayerUrl_}/Items('{itemCode}')?$expand=BillOfMaterialsLines";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.ASCII.GetBytes($"{usersap_}:{passwordsap_}")));

                var response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode) return detalleBOM;

                var json = await response.Content.ReadAsStringAsync();
                var obj = JObject.Parse(json);

                foreach (var linea in obj["BillOfMaterialsLines"])
                {
                    JObject detalle = new JObject
                    {
                        ["ItemCode"] = linea["ItemCode"].ToString(),
                        ["Quantity"] = Convert.ToDecimal(linea["Quantity"]) * cantidadFactura,
                        ["Price"] = Convert.ToDecimal(linea["Price"]),
                        ["LineTotal"] = Convert.ToDecimal(linea["LineTotal"]),
                        ["WarehouseCode"] = linea["WarehouseCode"].ToString()
                    };
                    detalleBOM.Add(detalle);
                }
            }

            return detalleBOM;
        }








        private async Task ProcesarFacturasAsync1(
    string servidor,
    string user,
    string password,
    string bases,
    string empresa)
        {
            progressBarFacturas.Visible = true;
            progressBarFacturas.Style = ProgressBarStyle.Blocks;
            progressBarFacturas.Value = 0;
            lblProgresoFacturas.Visible = true;

            var errores = new List<string>();
            var facturas = new JArray();

            int empresaInt = empresa == "ICG" ? 1 : 0;

            var filasSeleccionadas = dataGridView1.Rows
                .Cast<DataGridViewRow>()
                .Where(r => r.Cells["Seleccionar"].Value is bool b && b)
                .ToList();

            if (!filasSeleccionadas.Any())
            {
                MessageBox.Show("No hay facturas seleccionadas.");
                progressBarFacturas.Visible = false;
                lblProgresoFacturas.Visible = false;
                return;
            }

            progressBarFacturas.Maximum = filasSeleccionadas.Count;

            SemaphoreSlim sqlSemaphore = new SemaphoreSlim(4);
            int procesadas = 0;

            try
            {
                // 🔹 ARMADO DE FACTURAS (PARALELO CONTROLADO)
                var tareasArmado = filasSeleccionadas.Select(async row =>
                {
                    await sqlSemaphore.WaitAsync();

                    try
                    {
                        DateTime fechaDoc = DateTime.TryParse(
                            row.Cells["fecha"].Value?.ToString(),
                            out var f) ? f : DateTime.Now;

                        string cardCode = GenerarCardCode(
                            row.Cells["idcliente"].Value?.ToString());

                        if (string.IsNullOrWhiteSpace(cardCode))
                            throw new Exception("Factura sin CardCode");

                        JObject factura = new JObject
                        {
                            ["DocDate"] = DateTime.Now.ToString("yyyyMMdd"),
                            ["DocDueDate"] = DateTime.Now.AddDays(1).ToString("yyyyMMdd"),
                            ["TaxDate"] = fechaDoc,
                            ["CardCode"] = cardCode,
                            ["NumAtCard"] = row.Cells["numerofactura"].Value?.ToString(),
                            ["Series"] = Convert.ToInt32(row.Cells["Series"].Value),
                            ["Comments"] = "VENTAS",
                            ["JournalMemo"] = "VENTAS",
                            ["U_Exx_IP_Pago"] = "01",
                            ["U_tipo_comprob"] = "18",
                            ["U_NUM_AUTOR"] = row.Cells["numeroautorizacion"].Value?.ToString(),
                            ["FederalTaxID"] = row.Cells["idcliente"].Value?.ToString(),
                            ["U_EXX_SISTEMA"] = empresa,
                            ["U_EXX_PV"] = row.Cells["codigocv"].Value?.ToString(),
                            ["U_SER_EST"] = row.Cells["numerofactura"].Value?.ToString()?.Substring(0, 3),
                            ["U_SER_PE"] = row.Cells["numerofactura"].Value?.ToString()?.Substring(3, 3),
                            ["U_DOC_DECLARABLE"] = "S",
                            ["FolioPrefixString"] = "FV",
                            ["FolioNumber"] = row.Cells["folio"].Value?.ToString(),
                            ["PaymentType"] = row.Cells["formapago"].Value?.ToString() ?? "Efectivo",
                            ["DocumentLines"] = await ObtenerDetalleFacturaSqlAsync(
                                Convert.ToInt32(row.Cells["idfactura"].Value),
                                row.Cells["codigocv"].Value?.ToString())
                        };

                        lock (facturas)
                        {
                            facturas.Add(factura);
                        }
                    }
                    catch (Exception ex)
                    {
                        lock (errores)
                        {
                            errores.Add(ex.Message);
                        }
                    }
                    finally
                    {
                        int actual = Interlocked.Increment(ref procesadas);

                        if (!IsDisposed && IsHandleCreated)
                        {
                            BeginInvoke((Action)(() =>
                            {
                                progressBarFacturas.Value = actual;
                            }));
                        }

                        sqlSemaphore.Release();
                    }
                });

                await Task.WhenAll(tareasArmado);
            }
            finally
            {
                sqlSemaphore.Dispose();
            }

            if (!facturas.Any())
            {
                MessageBox.Show("No hay facturas válidas.");
                progressBarFacturas.Visible = false;
                lblProgresoFacturas.Visible = false;
                return;
            }

            // 🔹 ENVÍO A SAP
            lblProgresoFacturas.Text = "Enviando facturas a SAP...";
            progressBarFacturas.Style = ProgressBarStyle.Marquee;

            var login = new Login_
            {
                url = servidor,
                user = user,
                password = password,
                bases = bases
            };

            var service = new InvoiceServices(login);

            try
            {
                await service.ProcesarFacturasAsync(facturas, empresa);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error enviando facturas a SAP:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // 🔹 PROCESO DE PAGOS (ESPERADO, NO EN BACKGROUND)
            lblProgresoFacturas.Text = "Procesando pagos pendientes...";

            _pagosCts?.Cancel();
            _pagosCts = new CancellationTokenSource();

            try
            {
                //     await service.WorkerPagosAsync(empresaInt, _pagosCts.Token);

                var resultadoPagos =
    await service.WorkerPagosAsync(empresaInt, _pagosCts.Token);
            }
            catch (OperationCanceledException)
            {
                // cancelación controlada
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error procesando pagos:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed && IsHandleCreated)
                {
                    BeginInvoke((Action)(() =>
                    {
                        progressBarFacturas.Visible = false;
                        progressBarFacturas.Style = ProgressBarStyle.Blocks;
                        lblProgresoFacturas.Visible = false;
                    }));
                }
            }

            //// 🔹 MENSAJE FINAL
            //if (errores.Any())
            //{
            //    MessageBox.Show(
            //        $"Facturas procesadas con errores:\n{string.Join("\n", errores)}",
            //        "Resultado",
            //        MessageBoxButtons.OK,
            //        MessageBoxIcon.Warning);
            //}
            //else
            //{
            //    MessageBox.Show(
            //        "Facturas y pagos procesados correctamente.",
            //        "Éxito",
            //        MessageBoxButtons.OK,
            //        MessageBoxIcon.Information);
            //}


        }



        /*

        private async Task ProcesarFacturasAsync(
string servidor,
string user,
string password,
string bases,
string empresa)
        {
            progressBarFacturas.Visible = true;
            progressBarFacturas.Style = ProgressBarStyle.Blocks;
            progressBarFacturas.Value = 0;

            var errores = new List<string>();
            var facturas = new JArray();

            int empresaInt = empresa == "ICG" ? 1 : 0;

            var filasSeleccionadas = dataGridView1.Rows
                .Cast<DataGridViewRow>()
                .Where(r => r.Cells["Seleccionar"].Value is bool b && b)
                .ToList();

            if (!filasSeleccionadas.Any())
            {
                MessageBox.Show("No hay facturas seleccionadas.");
                progressBarFacturas.Visible = false;
                return;
            }

            progressBarFacturas.Maximum = filasSeleccionadas.Count;

            // 🔹 SEMÁFORO PARA ARMADO (SQL SAFE)
            SemaphoreSlim sqlSemaphore = null;

            try
            {
                sqlSemaphore = new SemaphoreSlim(4); // 👈 ajusta si quieres
                int procesadas = 0;

                var tareasArmado = filasSeleccionadas.Select(async row =>
                {
                    await sqlSemaphore.WaitAsync();

                    try
                    {
                        DateTime fechaDoc = DateTime.TryParse(
                            row.Cells["fecha"].Value?.ToString(),
                            out var f) ? f : DateTime.Now;

                        string cardCode = GenerarCardCode(row.Cells["idcliente"].Value?.ToString());
                        if (string.IsNullOrWhiteSpace(cardCode))
                            throw new Exception("Factura sin CardCode");

                        JObject factura = new JObject
                        {
                            ["DocDate"] = DateTime.Now.ToString("yyyyMMdd"),
                            ["DocDueDate"] = DateTime.Now.AddDays(1).ToString("yyyyMMdd"),
                            ["TaxDate"] = fechaDoc,
                            ["CardCode"] = cardCode,
                            ["NumAtCard"] = row.Cells["numerofactura"].Value?.ToString(),
                            ["Series"] = Convert.ToInt32(row.Cells["Series"].Value),
                            ["Comments"] = "VENTAS",
                            ["JournalMemo"] = "VENTAS",
                            ["U_Exx_IP_Pago"] = "01",
                            ["U_tipo_comprob"] = "18",
                            ["U_NUM_AUTOR"] = row.Cells["numeroautorizacion"].Value?.ToString(),
                            ["FederalTaxID"] = row.Cells["idcliente"].Value?.ToString(),
                            ["U_EXX_SISTEMA"] = empresa,
                            ["U_EXX_PV"] = row.Cells["codigocv"].Value?.ToString(),
                            ["U_SER_EST"] = row.Cells["numerofactura"].Value?.ToString()?.Substring(0, 3),
                            ["U_SER_PE"] = row.Cells["numerofactura"].Value?.ToString()?.Substring(3, 3),
                            ["U_DOC_DECLARABLE"] = "N",

                            ["FolioPrefixString"] = "FV",
                            ["FolioNumber"] = row.Cells["folio"].Value?.ToString(),
                            //  ["VatSum"] = "N",

                            ["PaymentType"] = row.Cells["formapago"].Value?.ToString() ?? "Efectivo",
                            ["DocumentLines"] = await ObtenerDetalleFacturaSqlAsync(
                                                           Convert.ToInt32(row.Cells["idfactura"].Value),
                                                           row.Cells["codigocv"].Value?.ToString())
                        };


                        lock (facturas)
                        {
                            facturas.Add(factura);
                        }
                    }
                    catch (Exception ex)
                    {
                        lock (errores)
                        {
                            errores.Add(ex.Message);
                        }
                    }
                    finally
                    {
                        int actual = Interlocked.Increment(ref procesadas);

                        if (!IsDisposed && IsHandleCreated)
                        {
                            BeginInvoke((Action)(() =>
                            {
                                progressBarFacturas.Value = actual;
                            }));
                        }

                        sqlSemaphore.Release();
                    }
                });

                await Task.WhenAll(tareasArmado);
            }
            finally
            {
                if (sqlSemaphore != null)
                    sqlSemaphore.Dispose();
            }

            if (!facturas.Any())
            {
                MessageBox.Show("No hay facturas válidas.");
                progressBarFacturas.Visible = false;
                return;
            }

            // 🔹 ENVÍO A SAP
            lblProgresoFacturas.Text = "Enviando facturas a SAP...";
            progressBarFacturas.Style = ProgressBarStyle.Marquee;

            var login = new Login_
            {
                url = servidor,
                user = user,
                password = password,
                bases = bases
            };

            var service = new InvoiceServices(login);

            try
            {
                await service.ProcesarFacturasAsync(facturas, empresa);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error enviando facturas a SAP:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // 🔹 WORKER DE PAGOS
            lblProgresoFacturas.Text = "Procesando pagos pendientes...";

            _pagosCts?.Cancel();
            _pagosCts = new CancellationTokenSource();

            _ = Task.Run(async () =>
            {
                try
                {
                    await service.WorkerPagosAsync(empresaInt, _pagosCts.Token);
                }
                catch (OperationCanceledException) { }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ Error pagos: " + ex.Message);
                }
                finally
                {
                    if (!IsDisposed && IsHandleCreated)
                    {
                        BeginInvoke((Action)(() =>
                        {
                            progressBarFacturas.Visible = false;
                            progressBarFacturas.Style = ProgressBarStyle.Blocks;
                            lblProgresoFacturas.Visible = false;
                        }));
                    }
                }
            });

            // 🔹 MENSAJE FINAL
            if (errores.Any())
            {
                MessageBox.Show(
                    $"Facturas procesadas con errores:\n{string.Join("\n", errores)}",
                    "Resultado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show(
                    "Facturas enviadas correctamente.\nLos pagos se procesan en segundo plano.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        */

        /*
                private async Task ProcesarFacturasAsync(
            string servidor,
            string user,
            string password,
            string bases,
            string empresa)
                {
                    progressBarFacturas.Visible = true;
                    progressBarFacturas.Style = ProgressBarStyle.Blocks;
                    progressBarFacturas.Value = 0;

                    var facturas = new JArray();
                    var errores = new List<string>();

                    int empresaInt = empresa == "ICG" ? 1 : 0;

                    var filasSeleccionadas = dataGridView1.Rows
                        .Cast<DataGridViewRow>()
                        .Where(r => r.Cells["Seleccionar"].Value is bool b && b)
                        .ToList();

                    if (!filasSeleccionadas.Any())
                    {
                        MessageBox.Show("No hay facturas seleccionadas.");
                        progressBarFacturas.Visible = false;
                        return;
                    }

                    progressBarFacturas.Maximum = filasSeleccionadas.Count;
                    int procesadas = 0;

                    // 🔹 1️⃣ ARMAR FACTURAS
                    foreach (var row in filasSeleccionadas)
                    {
                        try
                        {
                            DateTime fechaDoc = DateTime.TryParse(
                                row.Cells["fecha"].Value?.ToString(),
                                out var f) ? f : DateTime.Now;

                            string cardCode = GenerarCardCode(row.Cells["idcliente"].Value?.ToString());
                            if (string.IsNullOrWhiteSpace(cardCode))
                                throw new Exception("Factura sin CardCode");

                            JObject factura = new JObject
                            {
                                ["DocDate"] = DateTime.Now.ToString("yyyyMMdd"),
                                ["DocDueDate"] = DateTime.Now.AddDays(1).ToString("yyyyMMdd"),
                                ["TaxDate"] = fechaDoc,
                                ["CardCode"] = cardCode,
                                ["NumAtCard"] = row.Cells["numerofactura"].Value?.ToString(),
                                ["Series"] = Convert.ToInt32(row.Cells["Series"].Value),
                                ["Comments"] = "VENTAS",
                                ["JournalMemo"] = "VENTAS",
                                ["U_Exx_IP_Pago"] = "01",
                                ["U_tipo_comprob"] = "18",
                                ["U_NUM_AUTOR"] = row.Cells["numeroautorizacion"].Value?.ToString(),
                                ["FederalTaxID"] = row.Cells["idcliente"].Value?.ToString(),
                                ["U_EXX_SISTEMA"] = empresa,
                                ["U_EXX_PV"] = row.Cells["codigocv"].Value?.ToString(),
                                ["U_SER_EST"] = row.Cells["numerofactura"].Value?.ToString()?.Substring(0, 3),
                                ["U_SER_PE"] = row.Cells["numerofactura"].Value?.ToString()?.Substring(3, 3),
                                ["U_DOC_DECLARABLE"] = "N",

                                ["FolioPrefixString"] = "FV",
                                ["FolioNumber"] = row.Cells["folio"].Value?.ToString(),
                                //  ["VatSum"] = "N",

                                ["PaymentType"] = row.Cells["formapago"].Value?.ToString() ?? "Efectivo",
                                ["DocumentLines"] = await ObtenerDetalleFacturaSqlAsync(
                                    Convert.ToInt32(row.Cells["idfactura"].Value),
                                    row.Cells["codigocv"].Value?.ToString())
                            };






                            facturas.Add(factura);
                        }
                        catch (Exception ex)
                        {
                            errores.Add(ex.Message);
                        }
                        finally
                        {
                            procesadas++;
                            progressBarFacturas.Value = procesadas;
                            await Task.Delay(20);
                        }
                    }




                    if (!facturas.Any())
                    {
                        MessageBox.Show("No hay facturas válidas.");
                        progressBarFacturas.Visible = false;
                        return;
                    }

                    // 🔹 2️⃣ ENVÍO A SAP
                    lblProgresoFacturas.Text = "Enviando facturas a SAP...";
                    progressBarFacturas.Style = ProgressBarStyle.Marquee;

                    var login = new Login_
                    {
                        url = servidor,
                        user = user,
                        password = password,
                        bases = bases
                    };

                    var service = new InvoiceServices(login);

                    try
                    {
                        await service.ProcesarFacturasAsync(facturas, empresa);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Error enviando facturas a SAP:\n" + ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        progressBarFacturas.Visible = false;
                        return;
                    }

                    // 🔹 3️⃣ WORKER DE PAGOS
                    lblProgresoFacturas.Text = "Procesando pagos pendientes...";

                    _pagosCts?.Cancel();
                    _pagosCts = new CancellationTokenSource();

                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await service.WorkerPagosAsync(empresaInt, _pagosCts.Token);
                        }
                        catch (OperationCanceledException) { }
                        catch (Exception ex)
                        {
                            Console.WriteLine("❌ Error pagos: " + ex.Message);
                        }
                        finally
                        {
                            if (!IsDisposed && IsHandleCreated)
                            {
                                BeginInvoke((Action)(() =>
                                {
                                    progressBarFacturas.Visible = false;
                                    progressBarFacturas.Style = ProgressBarStyle.Blocks;
                                    lblProgresoFacturas.Visible = false;
                                }));
                            }
                        }
                    });

                    // 🔹 4️⃣ MENSAJE FINAL
                    if (errores.Any())
                    {
                        MessageBox.Show(
                            $"Facturas procesadas con errores:\n{string.Join("\n", errores)}",
                            "Resultado",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show(
                            "Facturas enviadas correctamente.\nLos pagos se procesan en segundo plano.",
                            "Éxito",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
                */


        /*
                private async Task ProcesarFacturasAsync(
            string servidor,
            string user,
            string password,
            string bases,
            string empresa)
                {
                    var facturas = new JArray();
                    var errores = new List<string>();

                    progressBarFacturas.Visible = true;
                    progressBarFacturas.Value = 0;
                    progressBarFacturas.Style = ProgressBarStyle.Blocks;

                    int empresaInt = empresa == "ICG" ? 1 : 0;

                    int totalSeleccionadas = dataGridView1.Rows.Cast<DataGridViewRow>()
                        .Count(r => (r.Cells["Seleccionar"].Value is bool s) && s);

                    if (totalSeleccionadas == 0)
                    {
                        MessageBox.Show("No hay facturas seleccionadas.");
                        progressBarFacturas.Visible = false;
                        return;
                    }

                    progressBarFacturas.Maximum = totalSeleccionadas;
                    int procesadas = 0;

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        try
                        {
                            bool seleccionado = row.Cells["Seleccionar"].Value != null &&
                                                Convert.ToBoolean(row.Cells["Seleccionar"].Value);
                            if (!seleccionado) continue;

                            DateTime fechaDoc = DateTime.TryParse(
                                row.Cells["fecha"].Value?.ToString(),
                                out DateTime f) ? f : DateTime.Now;

                            string cardCode = GenerarCardCode(row.Cells["idcliente"].Value?.ToString());
                            if (string.IsNullOrWhiteSpace(cardCode))
                                throw new Exception("Factura sin CardCode");

                            JObject factura = new JObject
                            {
                                ["DocDate"] = DateTime.Now.ToString("yyyyMMdd"),
                                ["DocDueDate"] = DateTime.Now.AddDays(1).ToString("yyyyMMdd"),
                                ["CardCode"] = cardCode,
                                ["NumAtCard"] = row.Cells["numerofactura"].Value?.ToString(),
                                ["Series"] = Convert.ToInt32(row.Cells["Series"].Value),
                                ["Comments"] = "VENTAS",
                                ["JournalMemo"] = "VENTAS",
                                ["U_EXX_SISTEMA"] = empresa,
                                ["TaxDate"] = fechaDoc,
                                ["PaymentType"] = row.Cells["formapago"].Value?.ToString() ?? "Efectivo",
                                ["DocumentLines"] = await ObtenerDetalleFacturaSqlAsync(
                                    Convert.ToInt32(row.Cells["idfactura"].Value),
                                    row.Cells["codigocv"].Value?.ToString())
                            };

                            facturas.Add(factura);
                            procesadas++;
                        }
                        catch (Exception ex)
                        {
                            errores.Add(ex.Message);
                        }
                        finally
                        {
                            progressBarFacturas.Value = procesadas;
                            await Task.Delay(30);
                        }
                    }

                    if (!facturas.Any())
                    {
                        MessageBox.Show("No hay facturas válidas.");
                        return;
                    }

                    lblProgresoFacturas.Text = "Enviando facturas a SAP...";
                    progressBarFacturas.Style = ProgressBarStyle.Marquee;

                    var login = new Login_
                    {
                        url = servidor,
                        user = user,
                        password = password,
                        bases = bases
                    };

                    var service = new InvoiceServices(login);

                    // 🔹 1️⃣ PROCESAR FACTURAS
                    await service.ProcesarFacturasAsync(facturas, empresa);

                    // 🔹 2️⃣ PROCESAR PAGOS (BACKGROUND)
                    lblProgresoFacturas.Text = "Procesando pagos pendientes...";

                    _pagosCts = new CancellationTokenSource();


                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await service.WorkerPagosAsync(empresaInt, _pagosCts.Token);
                        }
                        catch (OperationCanceledException)
                        {
                            Console.WriteLine("⛔ Pagos cancelados.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("❌ Error en pagos: " + ex.Message);
                        }
                        finally
                        {
                            // 🔹 Volver a UI thread
                            this.Invoke((Action)(() =>
                            {
                                progressBarFacturas.Visible = false;
                                progressBarFacturas.Style = ProgressBarStyle.Blocks;
                                lblProgresoFacturas.Visible = false;
                            }));
                        }
                    });

                    if (errores.Any())
                    {
                        MessageBox.Show(
                            $"Se procesaron con errores:\n{string.Join("\n", errores)}",
                            "Resultado",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show(
                            "Facturas enviadas correctamente.\nLos pagos se están procesando en segundo plano.",
                            "Éxito",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }


                */
        // ============================================
        // 🧾 Pagos
        // ============================================

        /*    private async Task ProcesarPagosAsync(string servidor, string user, string password, string bases, string empresa)
            {

                var pagos = new JArray();
                var errores = new List<string>();
                // 🔹 Mostrar y configurar ProgressBar
                progressBarFacturas.Visible = true;
                progressBarFacturas.Value = 0;
                progressBarFacturas.Style = ProgressBarStyle.Blocks;
                // 🔹 Contar cuántas facturas están seleccionadas
                int totalSeleccionadas = dataGridView1.Rows.Cast<DataGridViewRow>()
                    .Count(r => (r.Cells["Seleccionar"].Value is bool seleccionado) && seleccionado);

                if (totalSeleccionadas == 0)
                {
                    MessageBox.Show("No hay facturas seleccionadas.");
                    progressBarFacturas.Visible = false;
                    return;
                }

                progressBarFacturas.Maximum = totalSeleccionadas;
                int procesadas = 0;
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    decimal docTotal = Convert.ToDecimal(row.Cells["valorrecibido"].Value ?? 0);
                    // Parse fecha
                    DateTime fechaDoc = DateTime.TryParse(row.Cells["fecha"].Value?.ToString(), out DateTime tempFecha)
                        ? tempFecha
                        : DateTime.Now;
                    string fechavencimiento = fechaDoc.AddDays(1).ToString("yyyyMMdd");
                    string cardcode = GenerarCardCode(row.Cells["identificacioncliente"].Value?.ToString());
                    if (string.IsNullOrWhiteSpace(cardcode))
                        throw new Exception("Factura sin CardCode");
                    var login = new Login_ { url = servidor, user = user, password = password, bases = bases };
                    var service = new InvoiceServices(login);
                    int docentry = Convert.ToInt32(row.Cells["idsap"].Value ?? 0);
                    int empresaInt = cbempresa.SelectedValue != null ? Convert.ToInt32(cbempresa.SelectedValue) : 0;
                    await service.CrearPagoAsync_(cardcode, docTotal,docentry, fechaDoc, "Efectivo", empresaInt);

                    //cardCode, resultado, DocEntry, docDate, paymentType, empresaInt
                    await Task.Delay(50);

                }
            }
        */



        private async Task ProcesarPagosAsync_ParaleloControlado2(
    string servidor,
    string user,
    string password,
    string bases)
        {
            progressBarFacturas.Visible = true;
            progressBarFacturas.Value = 0;
            progressBarFacturas.Style = ProgressBarStyle.Blocks;

            var filas = dataGridView1.Rows
                .Cast<DataGridViewRow>()
                .Where(r => r.Cells["Seleccionar"].Value is bool sel && sel)
                .ToList();

            if (!filas.Any())
            {
                MessageBox.Show("No hay facturas seleccionadas.");
                progressBarFacturas.Visible = false;
                return;
            }

            progressBarFacturas.Maximum = filas.Count;
            btnprocesar.Enabled = false;

            var login = new Login_
            {
                url = servidor,
                user = user,
                password = password,
                bases = bases
            };

            var service = new InvoiceServices(login);

            int empresaInt = cbempresa.SelectedValue != null
                ? Convert.ToInt32(cbempresa.SelectedValue)
                : 0;

            var semaphore = new SemaphoreSlim(MAX_CONCURRENT_PAGOS);
            var tasks = new List<Task>();

            foreach (var row in filas)
            {
                tasks.Add(Task.Run(async () =>
                {
                    await semaphore.WaitAsync();
                    try
                    {
                        decimal docTotal = Convert.ToDecimal(row.Cells["valorrecibido"].Value ?? 0);
                        if (docTotal <= 0)
                            throw new Exception("Valor recibido inválido");

                        DateTime fechaDoc = DateTime.TryParse(
                            row.Cells["fecha"].Value?.ToString(),
                            out DateTime f) ? f : DateTime.Now;

                        string cardCode = GenerarCardCode(
                            row.Cells["identificacioncliente"].Value?.ToString());

                        if (string.IsNullOrWhiteSpace(cardCode))
                            throw new Exception("Factura sin CardCode");

                        int docEntry = Convert.ToInt32(row.Cells["idsap"].Value ?? 0);

                    //    await service.CrearPagoAsync_(
                    //        cardCode,
                    //        docTotal,
                    //        docEntry,
                    //        fechaDoc,
                    //        "Efectivo",
                    //        empresaInt);
                    //
                    }
                    catch (Exception ex)
                    {
                        Invoke(new Action(() =>
                        {
                            row.Cells["Observacion"].Value = ex.Message;
                            row.DefaultCellStyle.BackColor = Color.LightPink;
                        }));
                    }
                    finally
                    {
                        Invoke(new Action(() =>
                        {
                            progressBarFacturas.Value++;
                        }));

                        semaphore.Release();
                    }
                }));
            }

            await Task.WhenAll(tasks);

            btnprocesar.Enabled = true;
            progressBarFacturas.Visible = false;

            MessageBox.Show("Procesamiento de pagos finalizado.");
        }



private async Task ProcesarPagosAsync_ParaleloControlado(
    string servidor,
    string user,
    string password,
    string bases)
{
    progressBarFacturas.Visible = true;
    progressBarFacturas.Value = 0;

    var filas = dataGridView1.Rows
        .Cast<DataGridViewRow>()
        .Where(r => r.Cells["Seleccionar"].Value is bool sel && sel)
        .ToList();

    if (!filas.Any())
    {
        MessageBox.Show("No hay facturas seleccionadas.");
        progressBarFacturas.Visible = false;
        return;
    }

    progressBarFacturas.Maximum = filas.Count;
    btnprocesar.Enabled = false;

            //// 1️⃣ Login SAP único
            var login = new Login_
            {
                url = servidor,
                user = user,
                password = password,
                bases = bases
            };


            //   _login = login;
            cl_login _conexion = new cl_login();
            clmysqlBusinessInvoices _bpmysql = new clmysqlBusinessInvoices();


            string sessionId = _conexion.Cl_login(login);
            if (string.IsNullOrEmpty(sessionId))
            {
                Console.WriteLine("❌ Error: No se pudo iniciar sesión en SAP.");
                return;
            }

          //  2️⃣ Configuración cacheada

            var paymentConfigs = await _bpmysql.ObtenerPaymentConfigsSqlAsync();

    int empresaInt = cbempresa.SelectedValue != null
        ? Convert.ToInt32(cbempresa.SelectedValue)
        : 0;

    var semaphore = new SemaphoreSlim(MAX_CONCURRENT_PAGOS);
    var tasks = new List<Task>();

    foreach (var row in filas)
    {
        tasks.Add(Task.Run(async () =>
        {
            await semaphore.WaitAsync();
            try
            {
                var service = new InvoiceServices(login);

                await service.CrearPagoAsync_ParaleloSeguro(
                   sessionId,
                    paymentConfigs,
                    GenerarCardCode(row.Cells["identificacioncliente"].Value?.ToString()),
                    Convert.ToDecimal(row.Cells["valorrecibido"].Value),
                    Convert.ToInt32(row.Cells["idsap"].Value),
                    Convert.ToDateTime(row.Cells["fecha"].Value),
                    "Efectivo",
                    empresaInt);
            }
            catch (Exception ex)
            {
                Invoke(new Action(() =>
                {
                    row.Cells["Observacion"].Value = ex.Message;
                    row.DefaultCellStyle.BackColor = Color.LightPink;
                }));
            }
            finally
            {
                Invoke(new Action(() => progressBarFacturas.Value++));
                semaphore.Release();
            }
        }));
    }

    await Task.WhenAll(tasks);

            // 3️⃣ Logout final
      _conexion.cl_logout(login, sessionId);

            btnprocesar.Enabled = true;
    progressBarFacturas.Visible = false;

    MessageBox.Show("Procesamiento de pagos finalizado.");
}







       


        public async Task LogoutSAPAsync(Login_ cl, string sessionId)
        {
            try
            {
                string logoutUrl = cl.url + "/b1s/v1/Logout";

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(logoutUrl);
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Accept = "application/json";
                request.Headers.Add("Cookie", $"B1SESSION={sessionId}");
                request.ServerCertificateValidationCallback +=
                    (sender, certificate, chain, sslPolicyErrors) => true;

                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write("{}");
                }

                using (HttpWebResponse response = (HttpWebResponse)await request.GetResponseAsync())
                {
                    Console.WriteLine("🔒 Sesión SAP cerrada correctamente.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("⚠ Error cerrando sesión SAP: " + ex.Message);
            }
        }


        private async Task<JArray> ObtenerDetalleFacturaSqlAsync(int idFactura, object serie)
        {
            JArray detalles = new JArray();

            using (var conn = new SqlConnection(connectionStringSql))
            {
                await conn.OpenAsync();

                using (var cmd = new SqlCommand("sp_detalle_factura_cliente", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_idfactura", idFactura);
                    cmd.Parameters.AddWithValue("@empresa", cbempresa.SelectedValue);
                    cmd.Parameters.AddWithValue("@serie", serie ?? DBNull.Value);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            JObject linea = new JObject
                            {
                                ["ItemCode"] = reader["ItemCode"].ToString(),
                                ["Quantity"] = reader["Quantity"].ToString(),
                                ["Price"] = Convert.ToDecimal(reader["UnitPrice"]),
                                ["LineTotal"] = Convert.ToDecimal(reader["LineTotal"]),
                                ["WarehouseCode"] = reader["WarehouseCode"].ToString(),
                                ["VatGroup"] = reader["TaxCode"].ToString(),
                                ["U_EXX_Placa"] = reader["U_EXX_Placa"].ToString(),
                                ["CostingCode"] = reader["OcrCode"].ToString(),
                                ["CostingCode2"] = reader["OcrCode2"].ToString(),
                                ["U_EXX_ESTA"] = reader["OcrCode"].ToString(),
                                ["U_EXX_STC"] = reader["U_EXX_STC"].ToString(),
                                ["U_EXX_TURNO"] = reader["turno"].ToString(),
                                ["U_EXX_CONS"] = reader["idfactura"].ToString()
                            };
                            detalles.Add(linea);
                        }
                    }
                }
            }

            return detalles;
        }



        // ============================================
        // 🧮 NOTAS DE CRÉDITO
        // ============================================
        private async Task ProcesarNotasCreditoAsync(string servidor, string user, string password, string bases, string empresa)
        {
            var login = new Login_
            {
                url = "https://192.168.11.254:50000",
                user = usersap_,
                password = passwordsap_,
                bases = companydb_
            };

            var service = new InvoiceServices(login);
            string sessionId = service.ObtenerSession();

            if (string.IsNullOrEmpty(sessionId))
                throw new Exception("❌ No se pudo iniciar sesión en SAP");

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                bool seleccionado = row.Cells["Seleccionar"].Value != null &&
                                    Convert.ToBoolean(row.Cells["Seleccionar"].Value);
                if (!seleccionado) continue;

                string cardCode = GenerarCardCode(row.Cells["idcliente"].Value?.ToString());
                decimal docTotal = Convert.ToDecimal(row.Cells["valortotalfactura"].Value ?? 0);
                int idNotaCredito = Convert.ToInt32(row.Cells["idfactura"].Value ?? 0);
                string numfactura = row.Cells["numerofactura"].Value?.ToString();

         
               decimal totalivas = Convert.ToDecimal(row.Cells["totalivas"].Value ?? 0);
               string folionumber = row.Cells["numeroautorizacion"].Value?.ToString();
               int idnotacredito = Convert.ToInt32(row.Cells["idfactura"].Value ?? 0);

                string docdate = "";
                if (DateTime.TryParse(row.Cells["fecha"].Value?.ToString(), out DateTime parsedDate1))
                { docdate = parsedDate1.ToString("yyyyMMdd"); }

                string docdatefac = "";
                if (DateTime.TryParse(row.Cells["facefectadafecha"].Value?.ToString(), out DateTime parsedDate2))
                { docdatefac = parsedDate2.ToString("yyyyMMdd"); }

                JObject cabecera = new JObject
                {
                    ["DocDate"] = docdate,//DateTime.Now,
                    ["DocDueDate"] = docdate,//DateTime.Now.AddDays(7).ToString("yyyyMMdd"),
                    ["DocTaxDate"] = docdate,
                    ["CardCode"] = cardCode,
                    ["DocTotal"] = docTotal,
                    ["Comments"] = "Nc Zencillo" + row.Cells["numerofactura"].Value?.ToString(),
                    ["JournalMemo"] = "Nc Zencillo" + row.Cells["numerofactura"].Value?.ToString(),
                    ["Series"] = row.Cells["Series"].Value?.ToString(),
                    ["U_EXX_SISTEMA"] = empresa,
                    ["NumAtCard"]= numfactura,
                    ["TaxDate"] = docdate,
                    ["FederalTaxID"]= row.Cells["idcliente"].Value?.ToString(),
                    ["DiscountPercent"]=0,
                    ["VatSum"]= totalivas ,
                    ["DocTotalSys"]= docTotal,
                    ["DocCurrency"]="USD",
                    ["FolioPrefixString"]="NC",
                    ["FolioNumber"]=row.Cells["folio"].Value?.ToString(),
                    ["U_EXX_FE_TIPCOM"]="04",
                    ["U_EXX_FE_TIPAMB"]="2",
                    ["U_TIP_DOC_APLIC"]="18",
                    ["U_DOC_DECLARABLE"]= ConfigurationManager.AppSettings["declarable"],
                    ["U_NUM_AUTOR"] = string.Concat(row.Cells["numeroautorizacion"].Value?.ToString().Where(c => !char.IsWhiteSpace(c))),
                    ["U_SER_EST"]=row.Cells["numerofactura"].Value?.ToString()?.Substring(0, 3),
                    ["U_SER_PE"]=row.Cells["numerofactura"].Value?.ToString()?.Substring(3, 3),
                    ["U_EXX_SISTEMA"]="Zencillo",
                    ["U_tipo_comprob"]="04",
                    ["U_SER_EST_FR"]=  row.Cells["facefectadanumerofactura"].Value?.ToString()?.Substring(0, 3),
                    ["U_SER_PEFR"]=  row.Cells["facefectadanumerofactura"].Value?.ToString()?.Substring(3, 3),
                    ["U_NUM_FAC_REL"]=  row.Cells["facefectadafolio"].Value?.ToString(),
                    ["U_NUM_AUT_FR"] = row.Cells["facefectadanumeroautorizacion"].Value?.ToString(),
                    ["U_fecha_emi_doc_rel"]= docdatefac,
                    ["DocumentLines"] = new JArray()

                };

         

                // 🔹 Leer detalle desde SQL Server
                var detalle = await ObtenerDetalleNotaCreditoSql2Async(idNotaCredito, numfactura,service.ObtenerSession());
                cabecera["DocumentLines"] = detalle;

         
                await service.ProcesarNotaCreditoAsync(cabecera, "0", idNotaCredito);
                service.CerrarSession();
            }
        }

        //private async Task ProcesarNotasCreditoparalelo(string servidor, string user, string password, string bases, string empresa)
        //{
        //    var login = new Login_
        //    {
        //        url = "https://192.168.11.254:50000",
        //        user = usersap_,
        //        password = passwordsap_,
        //        bases = companydb_
        //    };

        //    var service = new InvoiceServices(login);
        //    string sessionId = service.ObtenerSession();

        //    if (string.IsNullOrEmpty(sessionId))
        //        throw new Exception("❌ No se pudo iniciar sesión en SAP");

        //    foreach (DataGridViewRow row in dataGridView1.Rows)
        //    {
        //        bool seleccionado = row.Cells["Seleccionar"].Value != null &&
        //                            Convert.ToBoolean(row.Cells["Seleccionar"].Value);
        //        if (!seleccionado) continue;

        //        string cardCode = GenerarCardCode(row.Cells["idcliente"].Value?.ToString());
        //        decimal docTotal = Convert.ToDecimal(row.Cells["valortotalfactura"].Value ?? 0);
        //        int idNotaCredito = Convert.ToInt32(row.Cells["idfactura"].Value ?? 0);
        //        string numfactura = row.Cells["numerofactura"].Value?.ToString();


        //        decimal totalivas = Convert.ToDecimal(row.Cells["totalivas"].Value ?? 0);
        //        string folionumber = row.Cells["numeroautorizacion"].Value?.ToString();
        //        int idnotacredito = Convert.ToInt32(row.Cells["idfactura"].Value ?? 0);

        //        string docdate = "";
        //        if (DateTime.TryParse(row.Cells["fecha"].Value?.ToString(), out DateTime parsedDate1))
        //        { docdate = parsedDate1.ToString("yyyyMMdd"); }

        //        string docdatefac = "";
        //        if (DateTime.TryParse(row.Cells["facefectadafecha"].Value?.ToString(), out DateTime parsedDate2))
        //        { docdatefac = parsedDate2.ToString("yyyyMMdd"); }

        //        JObject cabecera = new JObject
        //        {
        //            ["DocDate"] = DateTime.Now,
        //            ["DocDueDate"] = DateTime.Now.AddDays(7).ToString("yyyyMMdd"),
        //            ["DocTaxDate"] = docdate,
        //            ["CardCode"] = cardCode,
        //            ["DocTotal"] = docTotal,
        //            ["Comments"] = "Nc CORRECCIONES" + row.Cells["numerofactura"].Value?.ToString(),
        //            ["JournalMemo"] = "Nc CORRECCIONES" + row.Cells["numerofactura"].Value?.ToString(),
        //            ["Series"] = 10,
        //            ["U_EXX_SISTEMA"] = empresa,
        //            ["NumAtCard"] = numfactura,
        //            ["TaxDate"] = docdate,
        //            ["FederalTaxID"] = row.Cells["idcliente"].Value?.ToString(),
        //            ["DiscountPercent"] = 0,
        //            ["VatSum"] = totalivas,
        //            ["DocTotalSys"] = docTotal,
        //            ["DocCurrency"] = "USD",
        //            ["FolioPrefixString"] = "NC",
        //            ["FolioNumber"] = row.Cells["folio"].Value?.ToString(),
        //            ["U_EXX_FE_TIPCOM"] = "04",
        //            ["U_EXX_FE_TIPAMB"] = "2",
        //            ["U_TIP_DOC_APLIC"] = "18",
        //            ["U_DOC_DECLARABLE"] = ConfigurationManager.AppSettings["declarable"],
        //            ["U_NUM_AUTOR"] = string.Concat(row.Cells["numeroautorizacion"].Value?.ToString().Where(c => !char.IsWhiteSpace(c))),

        //            ["U_SER_EST"] = row.Cells["numerofactura"].Value?.ToString()?.Substring(0, 3),
        //            ["U_SER_PE"] = row.Cells["numerofactura"].Value?.ToString()?.Substring(3, 3),
        //            ["U_EXX_SISTEMA"] = "Zencillo",
        //            ["U_tipo_comprob"] = "04",
        //            ["U_SER_EST_FR"] = row.Cells["facefectadanumerofactura"].Value?.ToString()?.Substring(0, 3),
        //            ["U_SER_PEFR"] = row.Cells["facefectadanumerofactura"].Value?.ToString()?.Substring(3, 3),
        //            ["U_NUM_FAC_REL"] = row.Cells["facefectadafolio"].Value?.ToString(),
        //            ["U_NUM_AUT_FR"] = row.Cells["facefectadanumeroautorizacion"].Value?.ToString(),
        //            ["U_fecha_emi_doc_rel"] = docdatefac,
        //            ["DocumentLines"] = new JArray()

        //        };



        //        // 🔹 Leer detalle desde SQL Server
        //        var detalle = await ObtenerDetalleNotaCreditoSql2Async(idNotaCredito, numfactura, service.ObtenerSession());
        //        cabecera["DocumentLines"] = detalle;


        //        //await service.ProcesarNotaCreditoAsync(cabecera, "0", idNotaCredito);
        //        //service.CerrarSession();
        //    }
        //}


        public async Task<DataTable> EjecutarSPAsync(string nombreSP, object parametros = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionStringSql))
            {
                using (SqlCommand cmd = new SqlCommand(nombreSP, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Agregar parámetros si existen
                    if (parametros != null)
                    {
                        foreach (var prop in parametros.GetType().GetProperties())
                        {
                            cmd.Parameters.AddWithValue("@" + prop.Name,
                                prop.GetValue(parametros) ?? DBNull.Value);
                        }
                    }

                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        dt.Load(reader);
                    }
                }
            }

            return dt;
        }

        public async Task ProcesarNotasCreditoparalelo(string servidor, string user, string password, string bases, string empresa)
        {
            // 🔹 Configuración de SAP
            var login = new Login_
            {
                url = "https://192.168.11.254:50000",
                user = usersap_,
                password = passwordsap_,
                bases = companydb_
            };

            var service = new InvoiceServices(login);

            // 🔹 Obtener sesión
            string sessionId = service.ObtenerSession();
            if (string.IsNullOrEmpty(sessionId))
                throw new Exception("❌ No se pudo iniciar sesión en SAP");

            // 🔹 Obtener JSON de notas crédito pendientes desde el SP
            DataTable dt = await EjecutarSPAsync("sp_ObtenerFacturasPendientesJSON_Limpio_00");

            if (dt.Rows.Count == 0)
            {
                service.CerrarSession();
                return;
            }

            // 🔹 Control de paralelismo seguro
            int maxParalelo = 5; // puedes ajustar según tu servidor
            var semaphore = new SemaphoreSlim(maxParalelo);

            var tareas = dt.AsEnumerable().Select(async row =>
            {
                await semaphore.WaitAsync();

                int id = Convert.ToInt32(row["idInterno"]);

                try
                {
                    // 🔹 Convertir JSON string a JObject
                    string json = row["JsonSAP"].ToString();
                    JObject cabecera = JObject.Parse(json);

                    // 🔹 Enviar a SAP
                    await service.ProcesarNotaCreditoAsync(cabecera, sessionId, id);

                    // 🔹 Marcar como procesado en la base
                    await EjecutarSPAsync("sp_ActualizarEstadoFacturaSAP_00",
                        new { DocEntry = id, Estado = 1 });
                }
                catch (Exception ex)
                {
                    // 🔹 Marcar error en la base
                    await EjecutarSPAsync("sp_ActualizarEstadoFacturaSAP",
                        new { DocEntry = id, Estado = 2, MensajeError = ex.Message });
                }
                finally
                {
                    semaphore.Release();
                }

            }).ToList();

            await Task.WhenAll(tareas);

            // 🔹 Cerrar sesión SAP
            service.CerrarSession();
        }


        private async Task<DataTable> ObtenerNotasCreditoAsync()
        {
            DataTable dt = new DataTable();

            using (SqlConnection cn = new SqlConnection(connectionStringSql))
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerNotasCreditoPendientes", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                await cn.OpenAsync();

                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                dt.Load(dr);
            }

            return dt;
        }

        private async Task<JArray> ObtenerDetalleNotaCreditoSqlAsync(int idNotaCredito,string numerofactura)
        {
            JArray detalles = new JArray();

            using (var conn = new SqlConnection(connectionStringSql))
            {
                await conn.OpenAsync();

                using (var cmd = new SqlCommand("sp_detalle_nc_cliente", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_idfactura", idNotaCredito);

                    cmd.Parameters.AddWithValue("@empresa", cbempresa.SelectedValue);
                    cmd.Parameters.AddWithValue("@p_numeronc", numerofactura);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            JObject det = new JObject
                            {
                                ["ItemCode"] = reader["ItemCode"].ToString(),
                                ["Quantity"] = Convert.ToDecimal(reader["Quantity"]),
                                ["Price"] = Convert.ToDecimal(reader["UnitPrice"]),
                                ["WarehouseCode"] = reader["WarehouseCode"].ToString(),
                                ["TaxCode"] = reader["TaxCode"].ToString(),
                                ["CostingCode"] = reader["OcrCode"].ToString(),
                                ["CostingCode2"] = reader["OcrCode2"].ToString(),
                                ["U_EXX_ESTA"] = 0,
                                ["LineTotal"] = Convert.ToDecimal(reader["LineTotal"]),
                                ["U_EXX_CONS"] = reader["idfactura"].ToString(),
                                ["U_EXX_TURNO"] =0

                            };
                            detalles.Add(det);
                        }
                    }
                }
            }

            return detalles;
        }


        private async Task<JArray> ObtenerDetalleNotaCreditoSql2Async(
    int idNotaCredito,
    string numerofactura,
    string sessionId)
        {


            JArray detalles = new JArray();

            using (SqlConnection conn = new SqlConnection(connectionStringSql))
            {
                await conn.OpenAsync();

                using (SqlCommand cmd = new SqlCommand("sp_detalle_nc_cliente", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@p_idfactura", SqlDbType.Int).Value = idNotaCredito;
                    cmd.Parameters.Add("@empresa", SqlDbType.Int)
                        .Value = Convert.ToInt32(cbempresa.SelectedValue);
                    cmd.Parameters.Add("@p_numeronc", SqlDbType.VarChar)
                        .Value = numerofactura ?? (object)DBNull.Value;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            string itemCode = reader["ItemCode"].ToString();
                            decimal cantidad = reader["Quantity"] != DBNull.Value
                                ? Convert.ToDecimal(reader["Quantity"])
                                : 0m;

                            string warehouse = reader["WarehouseCode"].ToString();
                            string sucursal = reader["OcrCode"].ToString();
                            string departamento = reader["OcrCode2"].ToString();
                            decimal preciohijo = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0m;
                            
                            string taxCode = reader["TaxCode"]?.ToString();
                            string placa = reader["U_EXX_Placa"]?.ToString();
                            string estacion = "";
                            string consecutivo = reader["idfactura"].ToString();
                            string turno = "0";
                            


                            var hijosBOM = await ObtenerHijosBOMAsync(
                                itemCode,
                                cantidad,
                                warehouse,
                                sessionId,
                                sucursal,
                                departamento,preciohijo
                            );

                            if (hijosBOM.Count > 0)
                            {
                                // PADRE
                                detalles.Add(new JObject
                                {
                                    ["ItemCode"] = itemCode,
                                    ["Quantity"] = cantidad,
                                    ["Price"] = Convert.ToDecimal(reader["UnitPrice"]),
                                    ["WarehouseCode"] = warehouse,
                                    ["VatGroup"] = reader["TaxCode"].ToString(),
                               //     ["AccountCode"] = ConfigurationManager.AppSettings["AccountCodeNC"],
                                    ["CostingCode"] = sucursal,
                                    ["CostingCode2"] = departamento,
                                    ["U_EXX_Placa"] = placa,
                                    ["U_EXX_STC"] = estacion,
                                    ["U_EXX_CONS"] = consecutivo,
                                    ["U_EXX_ESTA"] = sucursal,
                                    ["U_EXX_TURNO"] = turno,
                                    ["TreeType"] = "iSalesTree"
                                });

                                // HIJOS
                                foreach (JObject hijo in hijosBOM)
                                {
                                    hijo.Remove("Price");
                                    hijo.Remove("LineTotal");
                                    hijo["TreeType"] = "iIngredient";
                                    detalles.Add(hijo);
                                }
                            }
                            else
                            {
                                // ITEM NORMAL
                                detalles.Add(new JObject
                                {
                                    ["ItemCode"] = itemCode,
                                    ["Quantity"] = cantidad,
                                    ["Price"] = Convert.ToDecimal(reader["UnitPrice"]),
                                    ["WarehouseCode"] = warehouse,
                                //    ["AccountCode"] = ConfigurationManager.AppSettings["AccountCodeNC"],
                                    ["VatGroup"] = reader["TaxCode"].ToString(),
                                    ["CostingCode"] = sucursal,
                                    ["CostingCode2"] = departamento,
                                    ["U_EXX_Placa"] = placa,
                                    ["U_EXX_STC"] = estacion,
                                    ["U_EXX_CONS"] = consecutivo,
                                    ["U_EXX_ESTA"] = sucursal,
                                    ["U_EXX_TURNO"] = turno,

                                }); ;
                            }
                        }
                    }
                }
            }

            return detalles;
        }


        public static class MathExtensions
        {
            public static int Clamp(int value, int min, int max)
            {
                return (value < min) ? min : (value > max) ? max : value;
            }
        }

        // ============================================
        // 📦 ÓRDENES
        // ============================================



        private async Task ProcesarOrdenesAsync(string servidor, string user, string password, string bases, string empresa)
        {
            // 1. Obtener solo las filas seleccionadas
            var filasSeleccionadas = dataGridView1.Rows.Cast<DataGridViewRow>()
                .Where(row => row.Cells["Seleccionar"].Value != null && Convert.ToBoolean(row.Cells["Seleccionar"].Value))
                .ToList();

            if (!filasSeleccionadas.Any()) return;

            // 2. Agrupar por el identificador único del documento
            var grupos = filasSeleccionadas.GroupBy(row => ((DataRowView)row.DataBoundItem).Row["ClaveUnica"].ToString());

            var login = new Login_ { url = servidor, user = user, password = password, bases = bases };
            var service = new InvoiceServices(login);
            var session = service.ObtenerSession();
            var generator = new SapJsonOrderGenerator(servidor, session);

            // 3. Configurar el reporte de progreso (Corrección de Math.Clamp aquí)
            var progress = new Progress<ProgresoProceso>(p =>
            {
                int valor = p.Porcentaje;
                if (valor < progressBarFacturas.Minimum) valor = progressBarFacturas.Minimum;
                if (valor > progressBarFacturas.Maximum) valor = progressBarFacturas.Maximum;

                progressBarFacturas.Value = valor;
                toolStripStatusLabel1.Text = p.Mensaje;
            });

            // 4. Procesar cada grupo como un único documento
            foreach (var grupo in grupos)
            {
                List<DataRow> itemsDelDocumento = grupo.Select(r => ((DataRowView)r.DataBoundItem).Row).ToList();

                // Generar el JSON consolidado
                string jsonSap = await generator.GenerarJsonAsync(itemsDelDocumento);
                JObject jObjectSap = JObject.Parse(jsonSap);

                // Grabar el documento completo
                await service.GrabarOrdenVentaAsync(jObjectSap, progress);

                await Task.Delay(100);
            }
        }

        //private async Task ProcesarOrdenesAsync(string servidor, string user, string password, string bases, string empresa)
        //{
        //    foreach (DataGridViewRow row in dataGridView1.Rows)
        //    {
        //        bool seleccionado = row.Cells["Seleccionar"].Value != null &&
        //                            Convert.ToBoolean(row.Cells["Seleccionar"].Value);
        //        if (!seleccionado) continue;

        //        var login = new Login_
        //        {
        //            url = servidor,
        //            user = user,
        //            password = password,
        //            bases = bases
        //        };





        //            var service = new InvoiceServices(login);
        //            var session = service.ObtenerSession();

        //            var generator = new SapJsonOrderGenerator(servidor, session);

        //            // 🔥 AQUÍ ESTÁ LA CORRECCIÓN
        //            string jsonSap = await generator.GenerarJsonAsync(
        //                ((DataRowView)row.DataBoundItem).Row
        //            );




        //            JObject jObjectSap = JObject.Parse(jsonSap);





        //        var progress = new Progress<ProgresoProceso>(p =>
        //        {
        //            // Evita errores por valores fuera de rango
        //            if (p.Porcentaje < progressBarFacturas.Minimum)
        //                p.Porcentaje = progressBarFacturas.Minimum;

        //            if (p.Porcentaje > progressBarFacturas.Maximum)
        //                p.Porcentaje = progressBarFacturas.Maximum;

        //            progressBarFacturas.Value = p.Porcentaje;

        //            toolStripStatusLabel1.Text = p.Mensaje;
        //        });



        //        await service.GrabarOrdenVentaAsync(jObjectSap, progress);
        //        await Task.Delay(100); // pequeña pausa para visualizar el avance (opcional)


        //    }
        //}


        //    private async Task ProcesarOrdenesAsync(
        //string servidor,
        //string user,
        //string password,
        //string bases,
        //string empresa)
        //    {
        //        // 🔵 Obtener filas seleccionadas
        //        var filasSeleccionadas = dataGridView1.Rows
        //            .Cast<DataGridViewRow>()
        //            .Where(r => r.Cells["Seleccionar"].Value != null &&
        //                        Convert.ToBoolean(r.Cells["Seleccionar"].Value))
        //            .Select(r => ((DataRowView)r.DataBoundItem).Row)
        //            .ToList();

        //        if (!filasSeleccionadas.Any())
        //            return;

        //        // 🔵 Agrupar por documento (ej: ClaveUnica o idfactura)
        //        var grupos = filasSeleccionadas
        //            .GroupBy(r => r["ClaveUnica"].ToString());

        //        var login = new Login_
        //        {
        //            url = servidor,
        //            user = user,
        //            password = password,
        //            bases = bases
        //        };

        //        var service = new InvoiceServices(login);

        //        foreach (var grupo in grupos)
        //        {
        //            var generator = new SapJsonOrderGenerator();

        //            // 🔥 Aquí ahora enviamos TODAS las líneas de la factura
        //            string jsonSap = generator.GenerarJson(grupo.ToList());

        //            JObject jObjectSap = JObject.Parse(jsonSap);

        //            var progress = new Progress<ProgresoProceso>(p =>
        //            {
        //                if (p.Porcentaje < progressBarFacturas.Minimum)
        //                    p.Porcentaje = progressBarFacturas.Minimum;

        //                if (p.Porcentaje > progressBarFacturas.Maximum)
        //                    p.Porcentaje = progressBarFacturas.Maximum;

        //                progressBarFacturas.Value = p.Porcentaje;
        //                toolStripStatusLabel1.Text = p.Mensaje;
        //            });

        //            await service.GrabarOrdenVentaAsync(jObjectSap, progress);

        //            await Task.Delay(100);
        //        }
        //    }





        /// <summary>
        /// ///////////////////////////////
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <returns></returns>
        /// 

        private async Task EliminarPagosAsync_ParaleloControlado(
    string servidor,
    string user,
    string password,
    string bases)
        {
            string connectionString = connectionStringSql;
            var lista = new List<(int DocEntry, int DocNum)>();

            // 1️⃣ Obtener pagos desde SQL
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                await conn.OpenAsync();

                using (SqlCommand cmd = new SqlCommand("sp_ObtenerDocEntryDocNum", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                    {
                        while (await dr.ReadAsync())
                        {
                            lista.Add((dr.GetInt32(0), dr.GetInt32(1)));
                        }
                    }
                }
            }

            if (lista.Count == 0)
            {
                Console.WriteLine("No hay pagos para cancelar.");
                return;
            }

            // 2️⃣ Login SAP
     
            int maxParalelo = 5;
            var semaphore = new SemaphoreSlim(maxParalelo);
            var tareas = new List<Task>();

            try
            {
                foreach (var item in lista)
                {
                    await semaphore.WaitAsync();

                    tareas.Add(Task.Run(async () =>
                    {
                        try
                        {

                            var login = new Login_
                            {
                                url = servidor,
                                user = user,
                                password = password,
                                bases = bases
                            };

                            cl_login _conexion = new cl_login();
                            string sessionId = _conexion.Cl_login(login);

                            if (string.IsNullOrEmpty(sessionId))
                            {
                                Console.WriteLine("❌ No se pudo iniciar sesión en SAP.");
                                return;
                            }


                            Console.WriteLine($"➡ Cancelando DocEntry={item.DocEntry}");

                            string r = await _conexion.CancelarPagoRecibidoAsync(login, item.DocEntry, sessionId);

                            if (r == "1")
                            {
                                Console.WriteLine($"✅ Cancelado DocEntry={item.DocEntry}");

                                // 3️⃣ CONSULTAR EL PAGO
                                string jsonPago = await _conexion.ConsultarPagoAsync(login, item.DocEntry, sessionId);

                                if (!string.IsNullOrEmpty(jsonPago))
                                {
                                    JObject pago = JObject.Parse(jsonPago);

                                    string cancelado = pago["Canceled"]?.ToString();
                                    int? docEntryFactura = null;

                                    if (pago["PaymentInvoices"] != null &&
                                        pago["PaymentInvoices"].HasValues)
                                    {
                                        docEntryFactura = (int?)pago["PaymentInvoices"][0]["DocEntry"];
                                    }

                                    // 4️⃣ GUARDAR EN SQL
                                    using (SqlConnection conn2 = new SqlConnection(connectionString))
                                    {
                                        await conn2.OpenAsync();

                                        using (SqlCommand cmd2 = new SqlCommand("sp_InsertarPagoCanceladoLog", conn2))
                                        {
                                            cmd2.CommandType = CommandType.StoredProcedure;

                                            cmd2.Parameters.AddWithValue("@DocEntryPago", item.DocEntry);
                                            cmd2.Parameters.AddWithValue("@DocNumPago", item.DocNum);
                                            cmd2.Parameters.AddWithValue("@DocEntryFactura", (object)docEntryFactura ?? DBNull.Value);
                                            cmd2.Parameters.AddWithValue("@CanceladoSAP", cancelado);

                                            await cmd2.ExecuteNonQueryAsync();
                                        }
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine($"⚠ No se pudo cancelar DocEntry={item.DocEntry}");
                            }
                            await LogoutSAPAsync(login, sessionId);
                            await Task.Delay(50);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"❌ Error DocEntry {item.DocEntry}: {ex.Message}");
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
                // 5️⃣ Logout SIEMPRE
               
                Console.WriteLine("🔒 Sesión SAP cerrada.");
            }
        }





        public List<int> ExtraerDocEntryFacturas(string json)
        {
            var lista = new List<int>();

            JObject obj = JObject.Parse(json);
            var invoices = obj["PaymentInvoices"];

            if (invoices == null)
                return lista;

            foreach (var inv in invoices)
            {
                int docEntryFactura = (int)inv["DocEntry"];
                lista.Add(docEntryFactura);
            }

            return lista;
        }


        private async Task GuardarPagoCanceladoSqlAsync(
    int docEntryPago,
    int docNumPago,
    int docEntryFactura,
    string canceladoSAP)
        {
            using (SqlConnection conn = new SqlConnection(connectionStringSql))
            {
                await conn.OpenAsync();

                using (SqlCommand cmd = new SqlCommand("sp_InsertarPagoCanceladoLog", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@DocEntryPago", docEntryPago);
                    cmd.Parameters.AddWithValue("@DocNumPago", docNumPago);
                    cmd.Parameters.AddWithValue("@DocEntryFactura", docEntryFactura);
                    cmd.Parameters.AddWithValue("@CanceladoSAP", canceladoSAP);

                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }


        /////////////////////
        private async Task BtnBuscar_ClickAsync(object sender, EventArgs e)
        {
            try
            {
                LimpiarDataGridView();

                // 🔹 Mostrar indicador de carga (opcional)
                Cursor = Cursors.WaitCursor;
                btnBuscar.Enabled = false;


               

                // ✅ Cargar resumen (ya asíncrono)
                await CargarResumenSqlAsync(6);
                await CargarResumenSqlAsync(2);
                await CargarResumenSqlAsync(3);
                // ✅ Lógica según tipo de documento
                switch (cbdocumentos.SelectedValue?.ToString())
                {
                    case "0":
                        paginaActual = 1;
                        await CargarFacturasAsync();   // versión asíncrona
                        break;

                    case "1":
                        paginaActual = 1;
                        await CargarNotasCreditoAsync(); // versión asíncrona
                        break;
                    case "2":
                        paginaActual = 1;
                        await CargarOrdenesAsync(); // versión asíncrona
                        break;
                    case "3":
                        paginaActual = 1;
                        await CargarPagosAsync(); // versión asíncrona
                        break;
                    default:
                       break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // 🔹 Restaurar estado
                Cursor = Cursors.Default;
                btnBuscar.Enabled = true;
            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {
            // código que se ejecuta al entrar al grupo
        }
        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            // ...
        }
        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            await BtnBuscar_ClickAsync(sender, e);
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click_1(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void txtpaginas_TextChanged(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (System.Text.RegularExpressions.Regex.IsMatch(txt.Text, "[^0-9]"))
            {
                txt.Text = System.Text.RegularExpressions.Regex.Replace(txt.Text, "[^0-9]", "");
                txt.SelectionStart = txt.Text.Length; 
            }

        }

        private void cbdocumentos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        
    }

    public class EmpresaOption
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }

        public override string ToString()
        {
            return Nombre; // Lo que se muestra en el ComboBox
        }
    }

    public class DocumentosOption
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }

        public override string ToString()
        {
            return Nombre; // Lo que se muestra en el ComboBox
        }
    }


}