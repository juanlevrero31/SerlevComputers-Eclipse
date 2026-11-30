using System;
using System.IO;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace SerlevComputers
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
            // Cargar el logo desde los recursos (movido aquí para evitar el error WFO3000 del Designer)
            System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
            System.IO.Stream stream = assembly.GetManifestResourceStream("SerlevComputers.Resources.SERLEV.png");
            if (stream != null)
            {
                this.pictureBoxLogo.Image = System.Drawing.Image.FromStream(stream);
            }

            ConfigurarEventos();
        }

        private void ConfigurarEventos()
        {
            txtPresupuesto.TextChanged += (s, e) => CalcularResta();
            txtAbono.TextChanged += (s, e) => CalcularResta();
            
            // Conexiones de los botones laterales
            btnNuevaOrden.Click += (s, e) => LimpiarCampos();
            btnBuscarOrden.Click += (s, e) => BuscarOrdenPorNumero();
            btnBuscarCliente.Click += (s, e) => BuscarOrdenPorNombre();
            
            // NUEVAS CONEXIONES (INCLUYENDO ELIMINAR)
            btnEliminarOrden.Click += (s, e) => EliminarOrden(); // <--- CONEXIÓN AGREGADA
            btnReimprimir.Click += (s, e) => ReimprimirTicket();
            btnReporteServicios.Click += (s, e) => MostrarReporte();
            btnEditarCondiciones.Click += (s, e) => MessageBox.Show("Próximamente: Edición de condiciones legales.", "SERLEV");
            btnConfiguracion.Click += (s, e) => MessageBox.Show("Próximamente: Configuración del sistema.", "SERLEV");
        }

        private void CalcularResta()
        {
            if (double.TryParse(txtPresupuesto.Text, out double presupuesto) && 
                double.TryParse(txtAbono.Text, out double abono))
            {
                txtRestaPagar.Text = (presupuesto - abono).ToString();
            }
            else
            {
                txtRestaPagar.Text = "";
            }
        }

        // --- LÓGICA DE FOTOS ---
        private void CargarFoto(PictureBox pb)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Imágenes|*.jpg;*.jpeg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pb.Image = Image.FromFile(ofd.FileName);
            }
        }

        private static byte[] ImageToByteArray(Image? imageIn)
        {
            if (imageIn == null) return Array.Empty<byte>();
            using (var ms = new MemoryStream())
            {
                imageIn.Save(ms, imageIn.RawFormat);
                return ms.ToArray();
            }
        }

        private void btnCargarFoto1_Click(object? sender, EventArgs e) => CargarFoto(pictureBox1);
        private void btnCargarFoto2_Click(object? sender, EventArgs e) => CargarFoto(pictureBox2);
        private void btnCargarFoto3_Click(object? sender, EventArgs e) => CargarFoto(pictureBox3);

        private static string LeerValor(SqliteDataReader reader, string columna)
        {
            return reader[columna] == DBNull.Value
                ? string.Empty
                : Convert.ToString(reader[columna]) ?? string.Empty;
        }

        // --- ELIMINAR ORDEN (NUEVA FUNCIÓN) ---
        private void EliminarOrden()
        {
            string ordenAEliminar = Microsoft.VisualBasic.Interaction.InputBox("Ingrese el Número de Orden que desea ELIMINAR:", "Eliminar Orden", "");
            
            if (string.IsNullOrWhiteSpace(ordenAEliminar)) return;

            DialogResult confirmacion = MessageBox.Show($"¿Está seguro que desea eliminar la orden N° {ordenAEliminar}? Esta acción no se puede deshacer.", 
                                                        "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            
            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    using (var connection = new SqliteConnection("Data Source=taller_completo.db"))
                    {
                        connection.Open();
                        var command = connection.CreateCommand();
                        command.CommandText = "DELETE FROM Ordenes WHERE OrdenServicio = $orden";
                        command.Parameters.AddWithValue("$orden", ordenAEliminar);
                        
                        int filasAfectadas = command.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            MessageBox.Show("Orden eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LimpiarCampos();
                        }
                        else
                        {
                            MessageBox.Show("No se encontró ninguna orden con ese número.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // --- GUARDAR ORDEN ---
        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtFalla.Text))
            {
                MessageBox.Show("Por favor, complete al menos el Nombre y la Falla.", "Campos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = new SqliteConnection("Data Source=taller_completo.db"))
                {
                    connection.Open();
                    
                    var createTableCmd = connection.CreateCommand();
                    createTableCmd.CommandText = @"
                        CREATE TABLE IF NOT EXISTS Ordenes (
                            ID INTEGER PRIMARY KEY AUTOINCREMENT,
                            OrdenServicio TEXT, Fecha TEXT, Documento TEXT, Telefono TEXT, Nombre TEXT, Direccion TEXT, 
                            TipoEquipo TEXT, Marca TEXT, Modelo TEXT, Serial TEXT, Accesorios TEXT, ClavePatron TEXT, 
                            Falla TEXT, Observaciones TEXT, Reparacion TEXT, FechaReparado TEXT, FechaEntregado TEXT, 
                            Estado TEXT, Presupuesto TEXT, Abono TEXT, RestaPagar TEXT, Foto1 TEXT, Foto2 TEXT, Foto3 TEXT
                        );";
                    createTableCmd.ExecuteNonQuery();
                    
                    var command = connection.CreateCommand();
                    command.CommandText = @"
                        INSERT INTO Ordenes (
                            OrdenServicio, Fecha, Documento, Telefono, Nombre, Direccion, 
                            TipoEquipo, Marca, Modelo, Serial, Accesorios, ClavePatron, 
                            Falla, Observaciones, Reparacion, FechaReparado, FechaEntregado, 
                            Estado, Presupuesto, Abono, RestaPagar, Foto1, Foto2, Foto3
                        ) VALUES (
                            $orden, $fecha, $doc, $tel, $nom, $dir, 
                            $tipo, $marca, $modelo, $serial, $accesorios, $clave, 
                            $falla, $obs, $rep, $fecRep, $fecEnt, 
                            $estado, $pres, $abono, $resta, $foto1, $foto2, $foto3
                        )";
                    
                    command.Parameters.AddWithValue("$orden", txtOrden.Text);
                    command.Parameters.AddWithValue("$fecha", txtFecha.Text);
                    command.Parameters.AddWithValue("$doc", txtDocumento.Text);
                    command.Parameters.AddWithValue("$tel", txtTelefono.Text);
                    command.Parameters.AddWithValue("$nom", txtNombre.Text);
                    command.Parameters.AddWithValue("$dir", txtDireccion.Text);
                    
                    string tipo = rbLaptop.Checked ? "Laptop" : (rbImpresora.Checked ? "Impresora" : (rbPC.Checked ? "PC" : "Otro"));
                    command.Parameters.AddWithValue("$tipo", tipo);
                    
                    command.Parameters.AddWithValue("$marca", txtMarca.Text);
                    command.Parameters.AddWithValue("$modelo", txtModelo.Text);
                    command.Parameters.AddWithValue("$serial", txtSerial.Text);
                    command.Parameters.AddWithValue("$accesorios", txtAccesorios.Text);
                    command.Parameters.AddWithValue("$clave", txtClave.Text);
                    
                    command.Parameters.AddWithValue("$falla", txtFalla.Text);
                    command.Parameters.AddWithValue("$obs", txtObservaciones.Text);
                    command.Parameters.AddWithValue("$rep", txtReparacion.Text);
                    command.Parameters.AddWithValue("$fecRep", txtFechaReparado.Text);
                    command.Parameters.AddWithValue("$fecEnt", txtFechaEntregado.Text);
                    
                    command.Parameters.AddWithValue("$estado", cmbEstado.Text);
                    command.Parameters.AddWithValue("$pres", txtPresupuesto.Text);
                    command.Parameters.AddWithValue("$abono", txtAbono.Text);
                    command.Parameters.AddWithValue("$resta", txtRestaPagar.Text);

                    command.Parameters.AddWithValue("$foto1", pictureBox1.Image != null ? Convert.ToBase64String(ImageToByteArray(pictureBox1.Image)) : "");
                    command.Parameters.AddWithValue("$foto2", pictureBox2.Image != null ? Convert.ToBase64String(ImageToByteArray(pictureBox2.Image)) : "");
                    command.Parameters.AddWithValue("$foto3", pictureBox3.Image != null ? Convert.ToBase64String(ImageToByteArray(pictureBox3.Image)) : "");
                    
                    command.ExecuteNonQuery();
                }

                MessageBox.Show("¡Orden guardada con éxito!", "SERLEV COMPUTERS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                DialogResult result = MessageBox.Show("¿Desea imprimir el ticket?", "SERLEV", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes) { ImprimirOrden(); }

                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- NUEVAS FUNCIONES DE LOS BOTONES ---
        private void ReimprimirTicket()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("No hay ninguna orden cargada para reimprimir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ImprimirOrden();
        }

        private void MostrarReporte()
        {
            try
            {
                using (var connection = new SqliteConnection("Data Source=taller_completo.db"))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = "SELECT COUNT(*) FROM Ordenes";
                    var total = command.ExecuteScalar();
                    MessageBox.Show($"Total de órdenes registradas en el sistema: {total}", "Reporte de Servicios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar el reporte: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- BÚSQUEDA ---
        private void BuscarOrdenPorNumero()
        {
            string orden = Microsoft.VisualBasic.Interaction.InputBox("Ingrese el Número de Orden:", "Buscar Orden", "");
            if (string.IsNullOrWhiteSpace(orden)) return;

            using (var connection = new SqliteConnection("Data Source=taller_completo.db"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT * FROM Ordenes WHERE OrdenServicio = $orden";
                command.Parameters.AddWithValue("$orden", orden);
                
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtOrden.Text = LeerValor(reader, "OrdenServicio");
                        txtFecha.Text = LeerValor(reader, "Fecha");
                        txtDocumento.Text = LeerValor(reader, "Documento");
                        txtTelefono.Text = LeerValor(reader, "Telefono");
                        txtNombre.Text = LeerValor(reader, "Nombre");
                        txtDireccion.Text = LeerValor(reader, "Direccion");
                        txtMarca.Text = LeerValor(reader, "Marca");
                        txtModelo.Text = LeerValor(reader, "Modelo");
                        txtSerial.Text = LeerValor(reader, "Serial");
                        txtAccesorios.Text = LeerValor(reader, "Accesorios");
                        txtClave.Text = LeerValor(reader, "ClavePatron");
                        txtFalla.Text = LeerValor(reader, "Falla");
                        txtObservaciones.Text = LeerValor(reader, "Observaciones");
                        txtReparacion.Text = LeerValor(reader, "Reparacion");
                        txtFechaReparado.Text = LeerValor(reader, "FechaReparado");
                        txtFechaEntregado.Text = LeerValor(reader, "FechaEntregado");
                        cmbEstado.Text = LeerValor(reader, "Estado");
                        txtPresupuesto.Text = LeerValor(reader, "Presupuesto");
                        txtAbono.Text = LeerValor(reader, "Abono");
                        txtRestaPagar.Text = LeerValor(reader, "RestaPagar");
                        
                        string tipo = LeerValor(reader, "TipoEquipo");
                        rbLaptop.Checked = (tipo == "Laptop");
                        rbImpresora.Checked = (tipo == "Impresora");
                        rbPC.Checked = (tipo == "PC");
                        rbOtro.Checked = (tipo == "Otro");
                    }
                    else
                    {
                        MessageBox.Show("No se encontró la orden.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void BuscarOrdenPorNombre()
        {
            string nombre = Microsoft.VisualBasic.Interaction.InputBox("Ingrese el Nombre del Cliente:", "Buscar Cliente", "");
            if (string.IsNullOrWhiteSpace(nombre)) return;

            using (var connection = new SqliteConnection("Data Source=taller_completo.db"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT * FROM Ordenes WHERE Nombre LIKE $nombre";
                command.Parameters.AddWithValue("$nombre", "%" + nombre + "%");
                
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtOrden.Text = LeerValor(reader, "OrdenServicio");
                        txtNombre.Text = LeerValor(reader, "Nombre");
                        txtTelefono.Text = LeerValor(reader, "Telefono");
                        txtFalla.Text = LeerValor(reader, "Falla");
                    }
                    else
                    {
                        MessageBox.Show("No se encontró el cliente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void LimpiarCampos()
        {
            txtOrden.Clear(); txtFecha.Clear(); txtDocumento.Clear(); txtTelefono.Clear(); txtNombre.Clear(); txtDireccion.Clear();
            txtMarca.Clear(); txtModelo.Clear(); txtSerial.Clear(); txtAccesorios.Clear(); txtClave.Clear();
            txtFalla.Clear(); txtObservaciones.Clear(); txtReparacion.Clear(); txtFechaReparado.Clear(); txtFechaEntregado.Clear();
            txtPresupuesto.Clear(); txtAbono.Clear(); txtRestaPagar.Clear();
            rbLaptop.Checked = false; rbImpresora.Checked = false; rbPC.Checked = false; rbOtro.Checked = false;
            cmbEstado.SelectedIndex = 0;
            pictureBox1.Image = null; pictureBox2.Image = null; pictureBox3.Image = null;
            txtOrden.Focus();
        }

        // --- IMPRESIÓN CON LOGO Y CONDICIONES ---
        private void ImprimirOrden()
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (s, e) =>
            {
                Graphics g = e.Graphics;
                Font fontTitulo = new Font("Segoe UI", 16, FontStyle.Bold);
                Font fontSubtitulo = new Font("Segoe UI", 10, FontStyle.Bold);
                Font fontNormal = new Font("Segoe UI", 10);
                Font fontCondiciones = new Font("Segoe UI", 7);
                float y = 20;

                System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
                System.IO.Stream stream = assembly.GetManifestResourceStream("SerlevComputers.Resources.SERLEV.png");
                if (stream != null)
                {
                    Image logo = Image.FromStream(stream);
                    
                    float logoAncho = 150;
                    float logoAlto = 60;
                    float xCentrado = (e.PageBounds.Width - logoAncho) / 2;
                    
                    g.DrawImage(logo, xCentrado, y, logoAncho, logoAlto);
                }
                y += 70;

                StringFormat formatoCentro = new StringFormat();
                formatoCentro.Alignment = StringAlignment.Center;

                float anchoPagina = e.PageBounds.Width;

                g.DrawString("SERLEV COMPUTERS", fontTitulo, Brushes.Black, anchoPagina / 2, y, formatoCentro); y += 30;
                g.DrawString("Servicio Técnico Especializado", fontNormal, Brushes.Black, anchoPagina / 2, y, formatoCentro); y += 20;
                g.DrawString($"Orden: {txtOrden.Text} | Fecha: {txtFecha.Text}", fontNormal, Brushes.Black, anchoPagina / 2, y, formatoCentro); y += 30;

                g.DrawLine(Pens.Black, 50, y, anchoPagina - 50, y); y += 15;

                g.DrawString($"Cliente: {txtNombre.Text} | Doc: {txtDocumento.Text} | Tel: {txtTelefono.Text}", fontNormal, Brushes.Black, 50, y); y += 20;
                g.DrawString($"Equipo: {txtMarca.Text} {txtModelo.Text} | Serial: {txtSerial.Text}", fontNormal, Brushes.Black, 50, y); y += 20;
                g.DrawString($"Falla: {txtFalla.Text}", fontNormal, Brushes.Black, 50, y); y += 20;
                g.DrawString($"Reparación: {txtReparacion.Text}", fontNormal, Brushes.Black, 50, y); y += 30;

                g.DrawLine(Pens.Black, 50, y, anchoPagina - 50, y); y += 15;

                g.DrawString("CONDICIONES DEL SERVICIO:", fontSubtitulo, Brushes.Black, 50, y); y += 15;
                string condiciones = "El respaldo de datos (backup) es responsabilidad exclusiva del cliente; el taller no responde por pérdidas de información. " +
                                     "El diagnóstico tiene costo en caso de no aceptarse el presupuesto. " +
                                     "La garantía cubre únicamente los repuestos reemplazados y la mano de obra especificada, quedando anulada si se violan las fajas de seguridad o por mal uso. " +
                                     "Pasados los 30 días desde el aviso de finalización o presupuesto sin retirar el equipo, se aplicarán cargos por almacenamiento; transcurridos 90 días se considerará abandonado. " +
                                     "Indispensable presentar este comprobante para el retiro.";

                RectangleF rectCondiciones = new RectangleF(50, y, anchoPagina - 100, 100);
                g.DrawString(condiciones, fontCondiciones, Brushes.Black, rectCondiciones);
                y += 100;

                g.DrawLine(Pens.Black, 50, y, anchoPagina - 50, y); y += 20;
                g.DrawString("Firma del Cliente: ___________________________", fontNormal, Brushes.Black, 50, y);
            };

            PrintDialog printDialog = new PrintDialog();
            printDialog.Document = pd;
            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                pd.Print();
            }
        }
    }
}