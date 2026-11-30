#nullable enable

namespace SerlevComputers
{
    partial class Form1
    {
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) { components.Dispose(); }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlBotonesLateral = new System.Windows.Forms.Panel();
            this.pnlCliente = new System.Windows.Forms.Panel();
            this.pnlEquipo = new System.Windows.Forms.Panel();
            this.pnlFalla = new System.Windows.Forms.Panel();
            this.pnlGestion = new System.Windows.Forms.Panel();
            this.pnlFotos = new System.Windows.Forms.Panel();

            // Inicialización de controles
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox(); // NUEVO LOGO
            this.lblTituloCliente = new System.Windows.Forms.Label();
            this.lblTituloEquipo = new System.Windows.Forms.Label();
            this.lblTituloFalla = new System.Windows.Forms.Label();
            this.lblTituloGestion = new System.Windows.Forms.Label();

            this.txtOrden = new System.Windows.Forms.TextBox();
            this.txtFecha = new System.Windows.Forms.TextBox();
            this.txtDocumento = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtDireccion = new System.Windows.Forms.TextBox();
            this.lblOrden = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblDocumento = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblDireccion = new System.Windows.Forms.Label();

            this.rbLaptop = new System.Windows.Forms.RadioButton();
            this.rbImpresora = new System.Windows.Forms.RadioButton();
            this.rbPC = new System.Windows.Forms.RadioButton();
            this.rbOtro = new System.Windows.Forms.RadioButton();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.txtModelo = new System.Windows.Forms.TextBox();
            this.txtSerial = new System.Windows.Forms.TextBox();
            this.txtAccesorios = new System.Windows.Forms.TextBox();
            this.txtClave = new System.Windows.Forms.TextBox();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblModelo = new System.Windows.Forms.Label();
            this.lblSerial = new System.Windows.Forms.Label();
            this.lblAccesorios = new System.Windows.Forms.Label();
            this.lblClave = new System.Windows.Forms.Label();

            this.txtFalla = new System.Windows.Forms.TextBox();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.txtReparacion = new System.Windows.Forms.TextBox();
            this.lblFalla = new System.Windows.Forms.Label();
            this.lblObservaciones = new System.Windows.Forms.Label();
            this.lblReparacion = new System.Windows.Forms.Label();

            this.txtFechaReparado = new System.Windows.Forms.TextBox();
            this.txtFechaEntregado = new System.Windows.Forms.TextBox();
            this.txtPresupuesto = new System.Windows.Forms.TextBox();
            this.txtAbono = new System.Windows.Forms.TextBox();
            this.txtRestaPagar = new System.Windows.Forms.TextBox();
            this.lblFechaReparado = new System.Windows.Forms.Label();
            this.lblFechaEntregado = new System.Windows.Forms.Label();
            this.lblPresupuesto = new System.Windows.Forms.Label();
            this.lblAbono = new System.Windows.Forms.Label();
            this.lblRestaPagar = new System.Windows.Forms.Label();
            this.cmbEstado = new System.Windows.Forms.ComboBox();

            this.btnNuevaOrden = new System.Windows.Forms.Button();
            this.btnEliminarOrden = new System.Windows.Forms.Button();
            this.btnReimprimir = new System.Windows.Forms.Button();
            this.btnReporteServicios = new System.Windows.Forms.Button();
            this.btnEditarCondiciones = new System.Windows.Forms.Button();
            this.btnBuscarOrden = new System.Windows.Forms.Button();
            this.btnBuscarCliente = new System.Windows.Forms.Button();
            this.btnConfiguracion = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();

            // Inicialización de fotos
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.btnCargarFoto1 = new System.Windows.Forms.Button();
            this.btnCargarFoto2 = new System.Windows.Forms.Button();
            this.btnCargarFoto3 = new System.Windows.Forms.Button();

            // --- CONFIGURACIÓN DE LA VENTANA ---
            this.Text = "SERLEV COMPUTERS - Sistema de Gestión Completo";
            this.Size = new System.Drawing.Size(1150, 900); // Más alta para que quepa todo
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);

            // --- LOGO CENTRADO EN LA PORTADA ---
            this.pictureBoxLogo.Location = new System.Drawing.Point(435, 10); // Centrado (Ancho ventana 1150 - ancho logo 280) / 2
            this.pictureBoxLogo.Size = new System.Drawing.Size(280, 80);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            // NOTA: La carga de la imagen se movió al constructor en Form1.cs para evitar el error WFO3000.
            this.Controls.Add(this.pictureBoxLogo);

            // --- PANEL LATERAL DE BOTONES ---
            this.pnlBotonesLateral.BackColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.pnlBotonesLateral.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlBotonesLateral.Width = 200;
            this.Controls.Add(this.pnlBotonesLateral);

            // Botones laterales (instanciados correctamente)
            this.btnNuevaOrden.Text = "Nueva Orden"; this.btnNuevaOrden.Size = new System.Drawing.Size(180, 40); this.btnNuevaOrden.Location = new System.Drawing.Point(10, 20); this.btnNuevaOrden.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnNuevaOrden.ForeColor = System.Drawing.Color.White; this.btnNuevaOrden.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEliminarOrden.Text = "Eliminar Orden"; this.btnEliminarOrden.Size = new System.Drawing.Size(180, 40); this.btnEliminarOrden.Location = new System.Drawing.Point(10, 70); this.btnEliminarOrden.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnEliminarOrden.ForeColor = System.Drawing.Color.White; this.btnEliminarOrden.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReimprimir.Text = "Reimprimir"; this.btnReimprimir.Size = new System.Drawing.Size(180, 40); this.btnReimprimir.Location = new System.Drawing.Point(10, 120); this.btnReimprimir.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnReimprimir.ForeColor = System.Drawing.Color.White; this.btnReimprimir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReporteServicios.Text = "Reporte Servicios"; this.btnReporteServicios.Size = new System.Drawing.Size(180, 40); this.btnReporteServicios.Location = new System.Drawing.Point(10, 170); this.btnReporteServicios.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnReporteServicios.ForeColor = System.Drawing.Color.White; this.btnReporteServicios.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEditarCondiciones.Text = "Editar Condiciones"; this.btnEditarCondiciones.Size = new System.Drawing.Size(180, 40); this.btnEditarCondiciones.Location = new System.Drawing.Point(10, 220); this.btnEditarCondiciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnEditarCondiciones.ForeColor = System.Drawing.Color.White; this.btnEditarCondiciones.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBuscarOrden.Text = "Buscar Orden"; this.btnBuscarOrden.Size = new System.Drawing.Size(180, 40); this.btnBuscarOrden.Location = new System.Drawing.Point(10, 270); this.btnBuscarOrden.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnBuscarOrden.ForeColor = System.Drawing.Color.White; this.btnBuscarOrden.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBuscarCliente.Text = "Buscar Cliente"; this.btnBuscarCliente.Size = new System.Drawing.Size(180, 40); this.btnBuscarCliente.Location = new System.Drawing.Point(10, 320); this.btnBuscarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnBuscarCliente.ForeColor = System.Drawing.Color.White; this.btnBuscarCliente.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnConfiguracion.Text = "Configuración"; this.btnConfiguracion.Size = new System.Drawing.Size(180, 40); this.btnConfiguracion.Location = new System.Drawing.Point(10, 370); this.btnConfiguracion.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnConfiguracion.ForeColor = System.Drawing.Color.White; this.btnConfiguracion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.pnlBotonesLateral.Controls.Add(this.btnNuevaOrden);
            this.pnlBotonesLateral.Controls.Add(this.btnEliminarOrden);
            this.pnlBotonesLateral.Controls.Add(this.btnReimprimir);
            this.pnlBotonesLateral.Controls.Add(this.btnReporteServicios);
            this.pnlBotonesLateral.Controls.Add(this.btnEditarCondiciones);
            this.pnlBotonesLateral.Controls.Add(this.btnBuscarOrden);
            this.pnlBotonesLateral.Controls.Add(this.btnBuscarCliente);
            this.pnlBotonesLateral.Controls.Add(this.btnConfiguracion);

            // --- PANEL CLIENTE ---
            this.pnlCliente.BackColor = System.Drawing.Color.White;
            this.pnlCliente.Location = new System.Drawing.Point(20, 100); // Bajado para el logo
            this.pnlCliente.Size = new System.Drawing.Size(900, 150);
            this.Controls.Add(this.pnlCliente);

            this.lblTituloCliente.Text = "DATOS DEL CLIENTE";
            this.lblTituloCliente.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTituloCliente.ForeColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.lblTituloCliente.Location = new System.Drawing.Point(10, 10);
            this.lblTituloCliente.AutoSize = true;
            this.pnlCliente.Controls.Add(this.lblTituloCliente);

            this.lblOrden.Text = "Orden de Servicio:"; this.lblOrden.Location = new System.Drawing.Point(20, 40); this.lblOrden.AutoSize = true;
            this.txtOrden.Location = new System.Drawing.Point(140, 37); this.txtOrden.Size = new System.Drawing.Size(150, 25);
            this.lblFecha.Text = "Fecha:"; this.lblFecha.Location = new System.Drawing.Point(320, 40); this.lblFecha.AutoSize = true;
            this.txtFecha.Location = new System.Drawing.Point(370, 37); this.txtFecha.Size = new System.Drawing.Size(120, 25);

            this.lblDocumento.Text = "Documento:"; this.lblDocumento.Location = new System.Drawing.Point(20, 75); this.lblDocumento.AutoSize = true;
            this.txtDocumento.Location = new System.Drawing.Point(140, 72); this.txtDocumento.Size = new System.Drawing.Size(150, 25);
            this.lblTelefono.Text = "Teléfono:"; this.lblTelefono.Location = new System.Drawing.Point(320, 75); this.lblTelefono.AutoSize = true;
            this.txtTelefono.Location = new System.Drawing.Point(370, 72); this.txtTelefono.Size = new System.Drawing.Size(150, 25);

            this.lblNombre.Text = "Nombre y Apellido:"; this.lblNombre.Location = new System.Drawing.Point(20, 110); this.lblNombre.AutoSize = true;
            this.txtNombre.Location = new System.Drawing.Point(140, 107); this.txtNombre.Size = new System.Drawing.Size(200, 25);
            this.lblDireccion.Text = "Dirección:"; this.lblDireccion.Location = new System.Drawing.Point(360, 110); this.lblDireccion.AutoSize = true;
            this.txtDireccion.Location = new System.Drawing.Point(430, 107); this.txtDireccion.Size = new System.Drawing.Size(250, 25);

            this.pnlCliente.Controls.AddRange(new System.Windows.Forms.Control[] { lblOrden, txtOrden, lblFecha, txtFecha, lblDocumento, txtDocumento, lblTelefono, txtTelefono, lblNombre, txtNombre, lblDireccion, txtDireccion });

            // --- PANEL EQUIPO ---
            this.pnlEquipo.BackColor = System.Drawing.Color.White;
            this.pnlEquipo.Location = new System.Drawing.Point(20, 270); // Bajado
            this.pnlEquipo.Size = new System.Drawing.Size(900, 150);
            this.Controls.Add(this.pnlEquipo);

            this.lblTituloEquipo.Text = "DATOS DEL EQUIPO";
            this.lblTituloEquipo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTituloEquipo.ForeColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.lblTituloEquipo.Location = new System.Drawing.Point(10, 10);
            this.lblTituloEquipo.AutoSize = true;
            this.pnlEquipo.Controls.Add(this.lblTituloEquipo);

            this.rbLaptop.Text = "Laptop"; this.rbLaptop.Location = new System.Drawing.Point(20, 40); this.rbLaptop.AutoSize = true;
            this.rbImpresora.Text = "Impresora"; this.rbImpresora.Location = new System.Drawing.Point(100, 40); this.rbImpresora.AutoSize = true;
            this.rbPC.Text = "PC Escritorio"; this.rbPC.Location = new System.Drawing.Point(200, 40); this.rbPC.AutoSize = true;
            this.rbOtro.Text = "Otro"; this.rbOtro.Location = new System.Drawing.Point(300, 40); this.rbOtro.AutoSize = true;

            this.lblMarca.Text = "Marca:"; this.lblMarca.Location = new System.Drawing.Point(20, 75); this.lblMarca.AutoSize = true;
            this.txtMarca.Location = new System.Drawing.Point(70, 72); this.txtMarca.Size = new System.Drawing.Size(150, 25);
            this.lblModelo.Text = "Modelo:"; this.lblModelo.Location = new System.Drawing.Point(240, 75); this.lblModelo.AutoSize = true;
            this.txtModelo.Location = new System.Drawing.Point(300, 72); this.txtModelo.Size = new System.Drawing.Size(150, 25);
            this.lblSerial.Text = "Serial:"; this.lblSerial.Location = new System.Drawing.Point(470, 75); this.lblSerial.AutoSize = true;
            this.txtSerial.Location = new System.Drawing.Point(520, 72); this.txtSerial.Size = new System.Drawing.Size(150, 25);

            this.lblAccesorios.Text = "Accesorios:"; this.lblAccesorios.Location = new System.Drawing.Point(20, 110); this.lblAccesorios.AutoSize = true;
            this.txtAccesorios.Location = new System.Drawing.Point(100, 107); this.txtAccesorios.Size = new System.Drawing.Size(250, 25);
            this.lblClave.Text = "Clave:"; this.lblClave.Location = new System.Drawing.Point(370, 110); this.lblClave.AutoSize = true;
            this.txtClave.Location = new System.Drawing.Point(420, 107); this.txtClave.Size = new System.Drawing.Size(150, 25);

            this.pnlEquipo.Controls.AddRange(new System.Windows.Forms.Control[] { rbLaptop, rbImpresora, rbPC, rbOtro, lblMarca, txtMarca, lblModelo, txtModelo, lblSerial, txtSerial, lblAccesorios, txtAccesorios, lblClave, txtClave });

            // --- PANEL FALLA ---
            this.pnlFalla.BackColor = System.Drawing.Color.White;
            this.pnlFalla.Location = new System.Drawing.Point(20, 440); // Bajado
            this.pnlFalla.Size = new System.Drawing.Size(900, 130);
            this.Controls.Add(this.pnlFalla);

            this.lblTituloFalla.Text = "DATOS DE LA FALLA";
            this.lblTituloFalla.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTituloFalla.ForeColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.lblTituloFalla.Location = new System.Drawing.Point(10, 10);
            this.lblTituloFalla.AutoSize = true;
            this.pnlFalla.Controls.Add(this.lblTituloFalla);

            this.lblFalla.Text = "Falla:"; this.lblFalla.Location = new System.Drawing.Point(20, 40); this.lblFalla.AutoSize = true;
            this.txtFalla.Location = new System.Drawing.Point(80, 37); this.txtFalla.Size = new System.Drawing.Size(790, 25);
            this.lblObservaciones.Text = "Observaciones:"; this.lblObservaciones.Location = new System.Drawing.Point(20, 75); this.lblObservaciones.AutoSize = true;
            this.txtObservaciones.Location = new System.Drawing.Point(120, 72); this.txtObservaciones.Size = new System.Drawing.Size(750, 25);
            this.lblReparacion.Text = "Reparación:"; this.lblReparacion.Location = new System.Drawing.Point(20, 105); this.lblReparacion.AutoSize = true;
            this.txtReparacion.Location = new System.Drawing.Point(120, 102); this.txtReparacion.Size = new System.Drawing.Size(750, 25);

            this.pnlFalla.Controls.AddRange(new System.Windows.Forms.Control[] { lblFalla, txtFalla, lblObservaciones, txtObservaciones, lblReparacion, txtReparacion });

            // --- PANEL GESTIÓN ---
            this.pnlGestion.BackColor = System.Drawing.Color.White;
            this.pnlGestion.Location = new System.Drawing.Point(20, 580); // Bajado
            this.pnlGestion.Size = new System.Drawing.Size(900, 150);
            this.Controls.Add(this.pnlGestion);

            this.lblTituloGestion.Text = "GESTIÓN DE REPARACIÓN";
            this.lblTituloGestion.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTituloGestion.ForeColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.lblTituloGestion.Location = new System.Drawing.Point(10, 10);
            this.lblTituloGestion.AutoSize = true;
            this.pnlGestion.Controls.Add(this.lblTituloGestion);

            this.lblFechaReparado.Text = "Fecha Reparado:"; this.lblFechaReparado.Location = new System.Drawing.Point(20, 40); this.lblFechaReparado.AutoSize = true;
            this.txtFechaReparado.Location = new System.Drawing.Point(130, 37); this.txtFechaReparado.Size = new System.Drawing.Size(120, 25);
            this.lblFechaEntregado.Text = "Fecha Entregado:"; this.lblFechaEntregado.Location = new System.Drawing.Point(270, 40); this.lblFechaEntregado.AutoSize = true;
            this.txtFechaEntregado.Location = new System.Drawing.Point(390, 37); this.txtFechaEntregado.Size = new System.Drawing.Size(120, 25);

            this.cmbEstado.Location = new System.Drawing.Point(540, 37); this.cmbEstado.Size = new System.Drawing.Size(150, 25);
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Items.AddRange(new object[] { "Por Revisar", "Pendiente", "En Reparación", "Reparado", "Entregado", "Sin Reparación" });
            this.cmbEstado.SelectedIndex = 0;

            this.lblPresupuesto.Text = "Presupuesto:"; this.lblPresupuesto.Location = new System.Drawing.Point(20, 80); this.lblPresupuesto.AutoSize = true;
            this.txtPresupuesto.Location = new System.Drawing.Point(120, 77); this.txtPresupuesto.Size = new System.Drawing.Size(100, 25);
            this.lblAbono.Text = "Abono:"; this.lblAbono.Location = new System.Drawing.Point(240, 80); this.lblAbono.AutoSize = true;
            this.txtAbono.Location = new System.Drawing.Point(300, 77); this.txtAbono.Size = new System.Drawing.Size(100, 25);
            this.lblRestaPagar.Text = "Resta a Pagar:"; this.lblRestaPagar.Location = new System.Drawing.Point(420, 80); this.lblRestaPagar.AutoSize = true;
            this.txtRestaPagar.Location = new System.Drawing.Point(520, 77); this.txtRestaPagar.Size = new System.Drawing.Size(100, 25);
            this.txtRestaPagar.ReadOnly = true;

            this.btnGuardar.Text = "GUARDAR ORDEN";
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.Location = new System.Drawing.Point(680, 100);
            this.btnGuardar.Size = new System.Drawing.Size(190, 40);
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            this.pnlGestion.Controls.Add(this.btnGuardar);

            this.pnlGestion.Controls.AddRange(new System.Windows.Forms.Control[] { lblFechaReparado, txtFechaReparado, lblFechaEntregado, txtFechaEntregado, cmbEstado, lblPresupuesto, txtPresupuesto, lblAbono, txtAbono, lblRestaPagar, txtRestaPagar });

            // --- PANEL FOTOS ---
            this.pnlFotos.BackColor = System.Drawing.Color.White;
            this.pnlFotos.Location = new System.Drawing.Point(20, 740); // Bajado
            this.pnlFotos.Size = new System.Drawing.Size(900, 80);
            this.Controls.Add(this.pnlFotos);

            // PictureBoxes y botones de fotos
            this.pictureBox1.Location = new System.Drawing.Point(20, 10); this.pictureBox1.Size = new System.Drawing.Size(150, 60); this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.Location = new System.Drawing.Point(190, 10); this.pictureBox2.Size = new System.Drawing.Size(150, 60); this.pictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.Location = new System.Drawing.Point(360, 10); this.pictureBox3.Size = new System.Drawing.Size(150, 60); this.pictureBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.btnCargarFoto1.Text = "📷 Cargar Foto"; this.btnCargarFoto1.Location = new System.Drawing.Point(530, 10); this.btnCargarFoto1.Size = new System.Drawing.Size(100, 25); this.btnCargarFoto1.Click += new System.EventHandler(this.btnCargarFoto1_Click);
            this.btnCargarFoto2.Text = "📷 Cargar Foto"; this.btnCargarFoto2.Location = new System.Drawing.Point(640, 10); this.btnCargarFoto2.Size = new System.Drawing.Size(100, 25); this.btnCargarFoto2.Click += new System.EventHandler(this.btnCargarFoto2_Click);
            this.btnCargarFoto3.Text = "📷 Cargar Foto"; this.btnCargarFoto3.Location = new System.Drawing.Point(750, 10); this.btnCargarFoto3.Size = new System.Drawing.Size(100, 25); this.btnCargarFoto3.Click += new System.EventHandler(this.btnCargarFoto3_Click);

            this.pnlFotos.Controls.Add(this.pictureBox1); this.pnlFotos.Controls.Add(this.pictureBox2); this.pnlFotos.Controls.Add(this.pictureBox3);
            this.pnlFotos.Controls.Add(this.btnCargarFoto1); this.pnlFotos.Controls.Add(this.btnCargarFoto2); this.pnlFotos.Controls.Add(this.btnCargarFoto3);
        }

        private System.ComponentModel.IContainer components = null!;

        // NUEVA DECLARACIÓN DEL LOGO
        private System.Windows.Forms.PictureBox pictureBoxLogo = null!;

        private System.Windows.Forms.Panel pnlCliente = null!;
        private System.Windows.Forms.Panel pnlEquipo = null!;
        private System.Windows.Forms.Panel pnlFalla = null!;
        private System.Windows.Forms.Panel pnlGestion = null!;
        private System.Windows.Forms.Panel pnlFotos = null!;
        private System.Windows.Forms.Panel pnlBotonesLateral = null!;

        private System.Windows.Forms.Label lblTituloCliente = null!;
        private System.Windows.Forms.Label lblTituloEquipo = null!;
        private System.Windows.Forms.Label lblTituloFalla = null!;
        private System.Windows.Forms.Label lblTituloGestion = null!;

        private System.Windows.Forms.TextBox txtOrden = null!;
        private System.Windows.Forms.TextBox txtFecha = null!;
        private System.Windows.Forms.TextBox txtDocumento = null!;
        private System.Windows.Forms.TextBox txtTelefono = null!;
        private System.Windows.Forms.TextBox txtNombre = null!;
        private System.Windows.Forms.TextBox txtDireccion = null!;
        private System.Windows.Forms.Label lblOrden = null!;
        private System.Windows.Forms.Label lblFecha = null!;
        private System.Windows.Forms.Label lblDocumento = null!;
        private System.Windows.Forms.Label lblTelefono = null!;
        private System.Windows.Forms.Label lblNombre = null!;
        private System.Windows.Forms.Label lblDireccion = null!;

        private System.Windows.Forms.RadioButton rbLaptop = null!;
        private System.Windows.Forms.RadioButton rbImpresora = null!;
        private System.Windows.Forms.RadioButton rbPC = null!;
        private System.Windows.Forms.RadioButton rbOtro = null!;
        private System.Windows.Forms.TextBox txtMarca = null!;
        private System.Windows.Forms.TextBox txtModelo = null!;
        private System.Windows.Forms.TextBox txtSerial = null!;
        private System.Windows.Forms.TextBox txtAccesorios = null!;
        private System.Windows.Forms.TextBox txtClave = null!;
        private System.Windows.Forms.Label lblMarca = null!;
        private System.Windows.Forms.Label lblModelo = null!;
        private System.Windows.Forms.Label lblSerial = null!;
        private System.Windows.Forms.Label lblAccesorios = null!;
        private System.Windows.Forms.Label lblClave = null!;

        private System.Windows.Forms.TextBox txtFalla = null!;
        private System.Windows.Forms.TextBox txtObservaciones = null!;
        private System.Windows.Forms.TextBox txtReparacion = null!;
        private System.Windows.Forms.Label lblFalla = null!;
        private System.Windows.Forms.Label lblObservaciones = null!;
        private System.Windows.Forms.Label lblReparacion = null!;

        private System.Windows.Forms.TextBox txtFechaReparado = null!;
        private System.Windows.Forms.TextBox txtFechaEntregado = null!;
        private System.Windows.Forms.TextBox txtPresupuesto = null!;
        private System.Windows.Forms.TextBox txtAbono = null!;
        private System.Windows.Forms.TextBox txtRestaPagar = null!;
        private System.Windows.Forms.Label lblFechaReparado = null!;
        private System.Windows.Forms.Label lblFechaEntregado = null!;
        private System.Windows.Forms.Label lblPresupuesto = null!;
        private System.Windows.Forms.Label lblAbono = null!;
        private System.Windows.Forms.Label lblRestaPagar = null!;
        private System.Windows.Forms.ComboBox cmbEstado = null!;

        private System.Windows.Forms.Button btnNuevaOrden = null!;
        private System.Windows.Forms.Button btnEliminarOrden = null!;
        private System.Windows.Forms.Button btnReimprimir = null!;
        private System.Windows.Forms.Button btnReporteServicios = null!;
        private System.Windows.Forms.Button btnEditarCondiciones = null!;
        private System.Windows.Forms.Button btnBuscarOrden = null!;
        private System.Windows.Forms.Button btnBuscarCliente = null!;
        private System.Windows.Forms.Button btnConfiguracion = null!;
        private System.Windows.Forms.Button btnGuardar = null!;

        private System.Windows.Forms.PictureBox pictureBox1 = null!;
        private System.Windows.Forms.PictureBox pictureBox2 = null!;
        private System.Windows.Forms.PictureBox pictureBox3 = null!;
        private System.Windows.Forms.Button btnCargarFoto1 = null!;
        private System.Windows.Forms.Button btnCargarFoto2 = null!;
        private System.Windows.Forms.Button btnCargarFoto3 = null!;
    }
}