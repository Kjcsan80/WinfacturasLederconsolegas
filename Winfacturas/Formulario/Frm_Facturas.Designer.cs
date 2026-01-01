
using MySql.Data.MySqlClient;
using System.Data;


namespace Winfacturas
{
    partial class Frm_Facturas
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtpaginas = new System.Windows.Forms.TextBox();
            this.cboformapago = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cbdocumentos = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbempresa = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.chckgrid = new System.Windows.Forms.CheckBox();
            this.btnprocesar = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpFin = new System.Windows.Forms.DateTimePicker();
            this.dtpInicio = new System.Windows.Forms.DateTimePicker();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblordenes = new System.Windows.Forms.Label();
            this.Orden = new System.Windows.Forms.Label();
            this.lblfacnc = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblfacICG = new System.Windows.Forms.Label();
            this.lblfaczencillo = new System.Windows.Forms.Label();
            this.lblFactura = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblPagina = new System.Windows.Forms.Label();
            this.btnSiguiente = new System.Windows.Forms.Button();
            this.btnAnterior = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.dgvformapago = new System.Windows.Forms.DataGridView();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.dgvpista = new System.Windows.Forms.DataGridView();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.progressBarFacturas = new System.Windows.Forms.ToolStripProgressBar();
            this.lblProgresoFacturas = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvformapago)).BeginInit();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvpista)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.AutoSize = true;
            this.groupBox1.Controls.Add(this.dataGridView1);
            this.groupBox1.Location = new System.Drawing.Point(19, 117);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(1295, 354);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(4, 19);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(1287, 331);
            this.dataGridView1.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.txtpaginas);
            this.groupBox2.Controls.Add(this.cboformapago);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.cbdocumentos);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.cbempresa);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.chckgrid);
            this.groupBox2.Controls.Add(this.btnprocesar);
            this.groupBox2.Controls.Add(this.btnBuscar);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.dtpFin);
            this.groupBox2.Controls.Add(this.dtpInicio);
            this.groupBox2.Location = new System.Drawing.Point(19, 4);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(1296, 105);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(1024, 16);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(130, 16);
            this.label10.TabIndex = 15;
            this.label10.Text = "Tamaño de Páginas";
            // 
            // txtpaginas
            // 
            this.txtpaginas.Location = new System.Drawing.Point(1189, 14);
            this.txtpaginas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtpaginas.Name = "txtpaginas";
            this.txtpaginas.Size = new System.Drawing.Size(71, 22);
            this.txtpaginas.TabIndex = 14;
            this.txtpaginas.Text = "30";
            this.txtpaginas.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtpaginas.TextChanged += new System.EventHandler(this.txtpaginas_TextChanged);
            // 
            // cboformapago
            // 
            this.cboformapago.FormattingEnabled = true;
            this.cboformapago.Location = new System.Drawing.Point(361, 64);
            this.cboformapago.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cboformapago.Name = "cboformapago";
            this.cboformapago.Size = new System.Drawing.Size(300, 24);
            this.cboformapago.TabIndex = 13;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(357, 46);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(82, 16);
            this.label9.TabIndex = 12;
            this.label9.Text = "Forma Pago";
            // 
            // cbdocumentos
            // 
            this.cbdocumentos.FormattingEnabled = true;
            this.cbdocumentos.Location = new System.Drawing.Point(127, 71);
            this.cbdocumentos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbdocumentos.Name = "cbdocumentos";
            this.cbdocumentos.Size = new System.Drawing.Size(201, 24);
            this.cbdocumentos.TabIndex = 11;
            this.cbdocumentos.SelectedIndexChanged += new System.EventHandler(this.cbdocumentos_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 71);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 16);
            this.label4.TabIndex = 10;
            this.label4.Text = "Tipo";
            // 
            // cbempresa
            // 
            this.cbempresa.FormattingEnabled = true;
            this.cbempresa.Location = new System.Drawing.Point(127, 41);
            this.cbempresa.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbempresa.Name = "cbempresa";
            this.cbempresa.Size = new System.Drawing.Size(201, 24);
            this.cbempresa.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 44);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "Empresa";
            // 
            // chckgrid
            // 
            this.chckgrid.AutoSize = true;
            this.chckgrid.Location = new System.Drawing.Point(687, 70);
            this.chckgrid.Margin = new System.Windows.Forms.Padding(4);
            this.chckgrid.Name = "chckgrid";
            this.chckgrid.Size = new System.Drawing.Size(144, 20);
            this.chckgrid.TabIndex = 7;
            this.chckgrid.Text = "Seleccionar Todos";
            this.chckgrid.UseVisualStyleBackColor = true;
            this.chckgrid.CheckedChanged += new System.EventHandler(this.chckgrid_CheckedChanged);
            // 
            // btnprocesar
            // 
            this.btnprocesar.Location = new System.Drawing.Point(1000, 57);
            this.btnprocesar.Margin = new System.Windows.Forms.Padding(4);
            this.btnprocesar.Name = "btnprocesar";
            this.btnprocesar.Size = new System.Drawing.Size(105, 30);
            this.btnprocesar.TabIndex = 5;
            this.btnprocesar.Text = "Procesar";
            this.btnprocesar.UseVisualStyleBackColor = true;
            this.btnprocesar.Click += new System.EventHandler(this.btnprocesar_Click_1);
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(883, 57);
            this.btnBuscar.Margin = new System.Windows.Forms.Padding(4);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(100, 28);
            this.btnBuscar.TabIndex = 4;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(400, 18);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Fecha Final:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 20);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Fecha de Inicio:";
            // 
            // dtpFin
            // 
            this.dtpFin.Location = new System.Drawing.Point(505, 14);
            this.dtpFin.Margin = new System.Windows.Forms.Padding(4);
            this.dtpFin.Name = "dtpFin";
            this.dtpFin.Size = new System.Drawing.Size(265, 22);
            this.dtpFin.TabIndex = 1;
            this.dtpFin.ValueChanged += new System.EventHandler(this.dateTimePicker2_ValueChanged);
            // 
            // dtpInicio
            // 
            this.dtpInicio.Location = new System.Drawing.Point(127, 11);
            this.dtpInicio.Margin = new System.Windows.Forms.Padding(4);
            this.dtpInicio.Name = "dtpInicio";
            this.dtpInicio.Size = new System.Drawing.Size(264, 22);
            this.dtpInicio.TabIndex = 0;
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.lblordenes);
            this.groupBox3.Controls.Add(this.Orden);
            this.groupBox3.Controls.Add(this.lblfacnc);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.lblfacICG);
            this.groupBox3.Controls.Add(this.lblfaczencillo);
            this.groupBox3.Controls.Add(this.lblFactura);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.lblPagina);
            this.groupBox3.Controls.Add(this.btnSiguiente);
            this.groupBox3.Controls.Add(this.btnAnterior);
            this.groupBox3.Location = new System.Drawing.Point(13, 482);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox3.Size = new System.Drawing.Size(593, 140);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Páginas";
            // 
            // lblordenes
            // 
            this.lblordenes.AutoSize = true;
            this.lblordenes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblordenes.Location = new System.Drawing.Point(492, 118);
            this.lblordenes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblordenes.Name = "lblordenes";
            this.lblordenes.Size = new System.Drawing.Size(17, 18);
            this.lblordenes.TabIndex = 13;
            this.lblordenes.Text = "0";
            this.lblordenes.Click += new System.EventHandler(this.label9_Click);
            // 
            // Orden
            // 
            this.Orden.AutoSize = true;
            this.Orden.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Orden.Location = new System.Drawing.Point(349, 118);
            this.Orden.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Orden.Name = "Orden";
            this.Orden.Size = new System.Drawing.Size(72, 18);
            this.Orden.TabIndex = 12;
            this.Orden.Text = "Ordenes";
            this.Orden.Click += new System.EventHandler(this.label10_Click);
            // 
            // lblfacnc
            // 
            this.lblfacnc.AutoSize = true;
            this.lblfacnc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfacnc.Location = new System.Drawing.Point(492, 92);
            this.lblfacnc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblfacnc.Name = "lblfacnc";
            this.lblfacnc.Size = new System.Drawing.Size(17, 18);
            this.lblfacnc.TabIndex = 11;
            this.lblfacnc.Text = "0";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(349, 92);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(136, 18);
            this.label8.TabIndex = 10;
            this.label8.Text = "Notas de Credito";
            // 
            // lblfacICG
            // 
            this.lblfacICG.AutoSize = true;
            this.lblfacICG.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfacICG.Location = new System.Drawing.Point(492, 66);
            this.lblfacICG.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblfacICG.Name = "lblfacICG";
            this.lblfacICG.Size = new System.Drawing.Size(17, 18);
            this.lblfacICG.TabIndex = 9;
            this.lblfacICG.Text = "0";
            // 
            // lblfaczencillo
            // 
            this.lblfaczencillo.AutoSize = true;
            this.lblfaczencillo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfaczencillo.Location = new System.Drawing.Point(492, 39);
            this.lblfaczencillo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblfaczencillo.Name = "lblfaczencillo";
            this.lblfaczencillo.Size = new System.Drawing.Size(17, 18);
            this.lblfaczencillo.TabIndex = 8;
            this.lblfaczencillo.Text = "0";
            // 
            // lblFactura
            // 
            this.lblFactura.AutoSize = true;
            this.lblFactura.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFactura.Location = new System.Drawing.Point(492, 15);
            this.lblFactura.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFactura.Name = "lblFactura";
            this.lblFactura.Size = new System.Drawing.Size(17, 18);
            this.lblFactura.TabIndex = 7;
            this.lblFactura.Text = "0";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(348, 68);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(99, 18);
            this.label7.TabIndex = 6;
            this.label7.Text = "Factura ICG";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(347, 42);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(129, 18);
            this.label6.TabIndex = 5;
            this.label6.Text = "Factura Zencillo";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(347, 15);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(117, 18);
            this.label5.TabIndex = 4;
            this.label5.Text = "Total Facturas";
            // 
            // lblPagina
            // 
            this.lblPagina.AutoSize = true;
            this.lblPagina.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPagina.Location = new System.Drawing.Point(28, 69);
            this.lblPagina.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPagina.Name = "lblPagina";
            this.lblPagina.Size = new System.Drawing.Size(18, 18);
            this.lblPagina.TabIndex = 3;
            this.lblPagina.Text = "..";
            // 
            // btnSiguiente
            // 
            this.btnSiguiente.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSiguiente.Location = new System.Drawing.Point(141, 38);
            this.btnSiguiente.Margin = new System.Windows.Forms.Padding(4);
            this.btnSiguiente.Name = "btnSiguiente";
            this.btnSiguiente.Size = new System.Drawing.Size(155, 26);
            this.btnSiguiente.TabIndex = 1;
            this.btnSiguiente.Text = "Siguiente >>";
            this.btnSiguiente.UseVisualStyleBackColor = true;
            this.btnSiguiente.Click += new System.EventHandler(this.btnSiguiente_Click_1);
            // 
            // btnAnterior
            // 
            this.btnAnterior.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnterior.Location = new System.Drawing.Point(11, 37);
            this.btnAnterior.Margin = new System.Windows.Forms.Padding(4);
            this.btnAnterior.Name = "btnAnterior";
            this.btnAnterior.Size = new System.Drawing.Size(123, 26);
            this.btnAnterior.TabIndex = 0;
            this.btnAnterior.Text = "<< Anterior";
            this.btnAnterior.UseVisualStyleBackColor = true;
            this.btnAnterior.Click += new System.EventHandler(this.btnAnterior_Click_1);
            // 
            // groupBox4
            // 
            this.groupBox4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox4.Controls.Add(this.dgvformapago);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(613, 479);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox4.Size = new System.Drawing.Size(295, 143);
            this.groupBox4.TabIndex = 3;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Facturas Forma Pago";
            // 
            // dgvformapago
            // 
            this.dgvformapago.AllowUserToAddRows = false;
            this.dgvformapago.AllowUserToDeleteRows = false;
            this.dgvformapago.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvformapago.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvformapago.Location = new System.Drawing.Point(3, 16);
            this.dgvformapago.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvformapago.Name = "dgvformapago";
            this.dgvformapago.ReadOnly = true;
            this.dgvformapago.RowHeadersWidth = 51;
            this.dgvformapago.RowTemplate.Height = 24;
            this.dgvformapago.Size = new System.Drawing.Size(289, 125);
            this.dgvformapago.TabIndex = 0;
            // 
            // groupBox5
            // 
            this.groupBox5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox5.Controls.Add(this.dgvpista);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(911, 479);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox5.Size = new System.Drawing.Size(391, 143);
            this.groupBox5.TabIndex = 4;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Facturacion por pista";
            // 
            // dgvpista
            // 
            this.dgvpista.AllowUserToAddRows = false;
            this.dgvpista.AllowUserToDeleteRows = false;
            this.dgvpista.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvpista.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvpista.Location = new System.Drawing.Point(3, 16);
            this.dgvpista.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvpista.Name = "dgvpista";
            this.dgvpista.ReadOnly = true;
            this.dgvpista.RowHeadersWidth = 51;
            this.dgvpista.RowTemplate.Height = 24;
            this.dgvpista.Size = new System.Drawing.Size(385, 125);
            this.dgvpista.TabIndex = 1;
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.progressBarFacturas,
            this.lblProgresoFacturas,
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 623);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 13, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1331, 28);
            this.statusStrip1.TabIndex = 5;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // progressBarFacturas
            // 
            this.progressBarFacturas.Name = "progressBarFacturas";
            this.progressBarFacturas.Size = new System.Drawing.Size(100, 20);
            // 
            // lblProgresoFacturas
            // 
            this.lblProgresoFacturas.Name = "lblProgresoFacturas";
            this.lblProgresoFacturas.Size = new System.Drawing.Size(0, 22);
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(151, 22);
            this.toolStripStatusLabel1.Text = "toolStripStatusLabel1";
            // 
            // Frm_Facturas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1331, 651);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Frm_Facturas";
            this.Text = "FormularioFacturas";
            this.Load += new System.EventHandler(this.Frm_Facturas_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvformapago)).EndInit();
            this.groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvpista)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpFin;
        private System.Windows.Forms.DateTimePicker dtpInicio;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lblPagina;
        private System.Windows.Forms.Button btnSiguiente;
        private System.Windows.Forms.Button btnAnterior;
        private System.Windows.Forms.Button btnprocesar;
        private System.Windows.Forms.CheckBox chckgrid;
        private System.Windows.Forms.ComboBox cbempresa;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbdocumentos;
        private System.Windows.Forms.Label lblfacICG;
        private System.Windows.Forms.Label lblfaczencillo;
        private System.Windows.Forms.Label lblFactura;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblfacnc;
        private System.Windows.Forms.Label lblordenes;
        private System.Windows.Forms.Label Orden;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.DataGridView dgvformapago;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.DataGridView dgvpista;
        private System.Windows.Forms.ComboBox cboformapago;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripProgressBar progressBarFacturas;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtpaginas;
        private System.Windows.Forms.ToolStripStatusLabel lblProgresoFacturas;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
    }
}

