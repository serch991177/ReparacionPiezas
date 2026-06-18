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
using System.Data;
using ReparacionPiezasApp.Data;

namespace ReparacionPiezasApp.Forms
{
    public partial class AdminPresupuestoForm : Form
    {
        private int idOrdenSeleccionada = 0;
        public AdminPresupuestoForm()
        {
            InitializeComponent();
            /*dgvOrdenes.CellClick += dgvOrdenes_CellClick;
            btnEnviarPresupuesto.Click += btnEnviarPresupuesto_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnCerrar.Click += btnCerrar_Click;*/
            ConfigurarTabla();
            CargarOrdenesSinPresupuesto();
        }
        private void ConfigurarTabla()
        {
            dgvOrdenes.ReadOnly = true;
            dgvOrdenes.AllowUserToAddRows = false;
            dgvOrdenes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrdenes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        // Cargamos órdenes que todavía no tienen presupuesto.
        private void CargarOrdenesSinPresupuesto()
        {
            using SqlConnection cn = new Conexion().ObtenerConexion();
            cn.Open();

            string sql = @"
                SELECT 
                    o.id_orden AS [Orden],
                    u.nombre AS [Cliente],
                    m.nombre AS [Material],
                    o.nombre_pieza AS [Pieza],
                    o.estado_orden AS [Estado]
                FROM OrdenesReparacion o
                INNER JOIN Usuarios u ON o.id_usuario = u.id_usuario
                INNER JOIN Materiales m ON o.id_material = m.id_material
                WHERE NOT EXISTS (
                    SELECT 1 FROM Presupuestos p WHERE p.id_orden = o.id_orden
                )
                ORDER BY o.id_orden DESC;";

            SqlDataAdapter da = new SqlDataAdapter(sql, cn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvOrdenes.DataSource = dt;
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        // Guardamos el id de la orden seleccionada.
        private void dgvOrdenes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            idOrdenSeleccionada = Convert.ToInt32(dgvOrdenes.Rows[e.RowIndex].Cells["Orden"].Value);
        }
        private void btnEnviarPresupuesto_Click(object sender, EventArgs e)
        {
            if (idOrdenSeleccionada == 0)
            {
                MessageBox.Show("Seleccione una orden.");
                return;
            }

            if (!decimal.TryParse(txtMonto.Text, out decimal monto))
            {
                MessageBox.Show("Ingrese un monto válido.");
                return;
            }

            if (txtDetalle.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el detalle del presupuesto.");
                return;
            }

            using SqlConnection cn = new Conexion().ObtenerConexion();
            cn.Open();

            string sql = @"
                INSERT INTO Presupuestos (id_orden, monto, detalle, estado_presupuesto)
                VALUES (@id_orden, @monto, @detalle, 'Enviado');

                UPDATE OrdenesReparacion
                SET estado_orden = 'Presupuesto enviado',
                    fecha_actualizacion = GETDATE()
                WHERE id_orden = @id_orden;

                INSERT INTO HistorialOrdenes (id_orden, accion, descripcion)
                VALUES (@id_orden, 'Presupuesto enviado', @detalle);";

            SqlCommand cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@id_orden", idOrdenSeleccionada);
            cmd.Parameters.AddWithValue("@monto", monto);
            cmd.Parameters.AddWithValue("@detalle", txtDetalle.Text.Trim());

            cmd.ExecuteNonQuery();

            MessageBox.Show("Presupuesto enviado correctamente.");

            txtMonto.Clear();
            txtDetalle.Clear();
            idOrdenSeleccionada = 0;
            CargarOrdenesSinPresupuesto();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarOrdenesSinPresupuesto();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvOrdenes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
