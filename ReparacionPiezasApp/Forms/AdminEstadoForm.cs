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

namespace ReparacionPiezasApp.Forms
{
    public partial class AdminEstadoForm : Form
    {
        private int idOrdenSeleccionada = 0;
        public AdminEstadoForm()
        {
            InitializeComponent();
            /*dgvOrdenes.CellClick += dgvOrdenes_CellClick;
            btnActualizarEstado.Click += btnActualizarEstado_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnCerrar.Click += btnCerrar_Click;*/
            CargarEstados();
            ConfigurarTabla();
            CargarOrdenes();
        }
        private void CargarEstados()
        {
            cmbEstadoPieza.Items.Clear();
            cmbEstadoPieza.Items.Add("Pendiente de revisión");
            cmbEstadoPieza.Items.Add("Recibido en tienda");
            cmbEstadoPieza.Items.Add("En reparación");
            cmbEstadoPieza.Items.Add("Reparación terminada");
            cmbEstadoPieza.Items.Add("Listo para recoger");
            cmbEstadoPieza.Items.Add("Entregado");

            cmbEstadoPieza.SelectedIndex = 0;
        }

        private void ConfigurarTabla()
        {
            dgvOrdenes.ReadOnly = true;
            dgvOrdenes.AllowUserToAddRows = false;
            dgvOrdenes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrdenes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
        private void CargarOrdenes()
        {
            using SqlConnection cn = new Conexion().ObtenerConexion();
            cn.Open();

            string sql = @"
                SELECT 
                    o.id_orden AS [Orden],
                    u.nombre AS [Cliente],
                    o.nombre_pieza AS [Pieza],
                    o.estado_orden AS [Estado orden],
                    o.estado_pieza AS [Estado pieza]
                FROM OrdenesReparacion o
                INNER JOIN Usuarios u ON o.id_usuario = u.id_usuario
                ORDER BY o.id_orden DESC;";

            SqlDataAdapter da = new SqlDataAdapter(sql, cn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvOrdenes.DataSource = dt;
        }
        private void dgvOrdenes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            idOrdenSeleccionada = Convert.ToInt32(dgvOrdenes.Rows[e.RowIndex].Cells["Orden"].Value);

            string estadoActual = dgvOrdenes.Rows[e.RowIndex].Cells["Estado pieza"].Value.ToString() ?? "";

            if (cmbEstadoPieza.Items.Contains(estadoActual))
            {
                cmbEstadoPieza.SelectedItem = estadoActual;
            }
        }
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarOrdenes();
        }

        private void btnActualizarEstado_Click(object sender, EventArgs e)
        {

            if (idOrdenSeleccionada == 0)
            {
                MessageBox.Show("Seleccione una orden.");
                return;
            }

            string nuevoEstado = cmbEstadoPieza.Text;

            using SqlConnection cn = new Conexion().ObtenerConexion();
            cn.Open();

            string sql = @"
                UPDATE OrdenesReparacion
                SET estado_pieza = @estado_pieza,
                    estado_orden = @estado_orden,
                    fecha_actualizacion = GETDATE()
                WHERE id_orden = @id_orden;

                INSERT INTO HistorialOrdenes (id_orden, accion, descripcion)
                VALUES (@id_orden, 'Estado actualizado', @descripcion);";

            SqlCommand cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@estado_pieza", nuevoEstado);
            cmd.Parameters.AddWithValue("@estado_orden", nuevoEstado);
            cmd.Parameters.AddWithValue("@id_orden", idOrdenSeleccionada);
            cmd.Parameters.AddWithValue("@descripcion", "La pieza cambió a estado: " + nuevoEstado);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Estado actualizado correctamente.");

            CargarOrdenes();
        }
    }
}
