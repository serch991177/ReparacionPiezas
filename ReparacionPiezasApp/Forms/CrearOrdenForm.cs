using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ReparacionPiezasApp.Data;
using ReparacionPiezasApp.Sesion;

namespace ReparacionPiezasApp.Forms
{
    public partial class CrearOrdenForm : Form
    {
        // Aquí guardaremos la ruta de la imagen seleccionada.
        private string rutaImagenSeleccionada = "";
        public CrearOrdenForm()
        {
            InitializeComponent();
           /* btnSubirImagen.Click += btnSubirImagen_Click;
            btnEnviar.Click += btnEnviar_Click;
            btnCerrar.Click += btnCerrar_Click;*/
            CargarMateriales();
        }
        // Este método carga los materiales disponibles en el ComboBox.
        private void CargarMateriales()
        {
            using SqlConnection cn = new Conexion().ObtenerConexion();
            cn.Open();
            string sql = "SELECT id_material, nombre FROM Materiales WHERE activo = 1;";
            SqlDataAdapter da = new SqlDataAdapter(sql, cn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmbMaterial.DataSource = dt;
            cmbMaterial.DisplayMember = "nombre";
            cmbMaterial.ValueMember = "id_material";
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        // Este método permite escoger una imagen desde la computadora.
        private void btnSubirImagen_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialogo = new OpenFileDialog();
            dialogo.Title = "Seleccionar imagen de la pieza";
            dialogo.Filter = "Imágenes|*.jpg;*.jpeg;*.png";
            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                rutaImagenSeleccionada = dialogo.FileName;
                picPieza.Image = Image.FromFile(rutaImagenSeleccionada);
            }
        }
        // Este método crea la orden de reparación.
        private void btnEnviar_Click(object sender, EventArgs e)
        {
            if (cmbMaterial.SelectedValue == null || txtNombrePieza.Text.Trim() == "" || txtDescripcion.Text.Trim() == "")
            {
                MessageBox.Show("Complete los datos de la orden.");
                return;
            }

            try
            {
                string rutaFinalImagen = GuardarImagenEnProyecto();
                using SqlConnection cn = new Conexion().ObtenerConexion();
                cn.Open();
                string sql = @"
                    INSERT INTO OrdenesReparacion
                    (id_usuario, id_material, nombre_pieza, descripcion_pieza, ruta_imagen, estado_orden, estado_pieza)
                    OUTPUT INSERTED.id_orden
                    VALUES
                    (@id_usuario, @id_material, @nombre_pieza, @descripcion, @ruta_imagen, 'Enviada', 'Pendiente de revisión');";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@id_usuario", SesionActual.IdUsuario);
                cmd.Parameters.AddWithValue("@id_material", Convert.ToInt32(cmbMaterial.SelectedValue));
                cmd.Parameters.AddWithValue("@nombre_pieza", txtNombrePieza.Text.Trim());
                cmd.Parameters.AddWithValue("@descripcion", txtDescripcion.Text.Trim());
                cmd.Parameters.AddWithValue("@ruta_imagen", rutaFinalImagen);
                int idOrden = Convert.ToInt32(cmd.ExecuteScalar());
                RegistrarHistorialOrden(idOrden, "Orden creada", "El usuario envió una pieza para reparación.");
                MessageBox.Show("Orden enviada correctamente. Ahora debe esperar el presupuesto.");
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al enviar orden: " + ex.Message);
            }
        }
        // Este método copia la imagen a una carpeta del sistema.
        private string GuardarImagenEnProyecto()
        {
            if (rutaImagenSeleccionada == "")
            {
                return "";
            }
            string carpeta = Path.Combine(Application.StartupPath, "ImagenesPiezas");
            if (!Directory.Exists(carpeta))
            {
                Directory.CreateDirectory(carpeta);
            }
            string nombreArchivo = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + Path.GetFileName(rutaImagenSeleccionada);
            string rutaDestino = Path.Combine(carpeta, nombreArchivo);
            File.Copy(rutaImagenSeleccionada, rutaDestino, true);
            return rutaDestino;
        }
        // Este método guarda un registro en el historial de órdenes.
        private void RegistrarHistorialOrden(int idOrden, string accion, string descripcion)
        {
            using SqlConnection cn = new Conexion().ObtenerConexion();
            cn.Open();
            string sql = @"
                INSERT INTO HistorialOrdenes (id_orden, accion, descripcion)
                VALUES (@id_orden, @accion, @descripcion);";
            SqlCommand cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@id_orden", idOrden);
            cmd.Parameters.AddWithValue("@accion", accion);
            cmd.Parameters.AddWithValue("@descripcion", descripcion);
            cmd.ExecuteNonQuery();
        }
        // Limpiamos los campos para una nueva orden.
        private void LimpiarFormulario()
        {
            txtNombrePieza.Clear();
            txtDescripcion.Clear();
            rutaImagenSeleccionada = "";
            picPieza.Image = null;
        }
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
