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
    public partial class MisPresupuestosForm : Form
    {
        private int idPresupuestoSeleccionado = 0;
        private int idOrdenSeleccionada = 0;
        public MisPresupuestosForm()
        {
            InitializeComponent();
            /*dgvPresupuestos.CellClick += dgvPresupuestos_CellClick;
            btnAprobar.Click += btnAprobar_Click;
            btnDenegar.Click += btnDenegar_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnCerrar.Click += btnCerrar_Click;*/
            ConfigurarTabla();
            CargarPresupuestos();
        }
        private void ConfigurarTabla()
        {
            dgvPresupuestos.ReadOnly = true;
            dgvPresupuestos.AllowUserToAddRows = false;
            dgvPresupuestos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPresupuestos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        // Cargamos presupuestos del usuario que inició sesión.
        private void CargarPresupuestos()
        {
            using SqlConnection cn = new Conexion().ObtenerConexion();
            cn.Open();

            string sql = @"
                SELECT 
                    p.id_presupuesto AS [Presupuesto],
                    o.id_orden AS [Orden],
                    o.nombre_pieza AS [Pieza],
                    p.monto AS [Monto],
                    p.detalle AS [Detalle],
                    p.estado_presupuesto AS [Estado]
                FROM Presupuestos p
                INNER JOIN OrdenesReparacion o ON p.id_orden = o.id_orden
                WHERE o.id_usuario = @id_usuario
                ORDER BY p.id_presupuesto DESC;";

            SqlCommand cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@id_usuario", SesionActual.IdUsuario);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvPresupuestos.DataSource = dt;
        }

        private void dgvPresupuestos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            idPresupuestoSeleccionado = Convert.ToInt32(dgvPresupuestos.Rows[e.RowIndex].Cells["Presupuesto"].Value);
            idOrdenSeleccionada = Convert.ToInt32(dgvPresupuestos.Rows[e.RowIndex].Cells["Orden"].Value);
        }

        private void btnAprobar_Click(object sender, EventArgs e)
        {
            CambiarEstadoPresupuesto("Aprobado");
        }

        private void btnDenegar_Click(object sender, EventArgs e)
        {
            CambiarEstadoPresupuesto("Denegado");
        }
        // Este método sirve para aprobar o denegar.
        private void CambiarEstadoPresupuesto(string estado)
        {
            if (idPresupuestoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un presupuesto.");
                return;
            }

            using SqlConnection cn = new Conexion().ObtenerConexion();
            cn.Open();

            string nuevoEstadoOrden = estado == "Aprobado"
                ? "Presupuesto aprobado"
                : "Presupuesto denegado";

            string sql = @"
                UPDATE Presupuestos
                SET estado_presupuesto = @estado,
                    fecha_respuesta = GETDATE()
                WHERE id_presupuesto = @id_presupuesto;

                UPDATE OrdenesReparacion
                SET estado_orden = @estado_orden,
                    fecha_actualizacion = GETDATE()
                WHERE id_orden = @id_orden;

                INSERT INTO HistorialOrdenes (id_orden, accion, descripcion)
                VALUES (@id_orden, @accion, @descripcion);";

            SqlCommand cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@estado", estado);
            cmd.Parameters.AddWithValue("@estado_orden", nuevoEstadoOrden);
            cmd.Parameters.AddWithValue("@id_presupuesto", idPresupuestoSeleccionado);
            cmd.Parameters.AddWithValue("@id_orden", idOrdenSeleccionada);
            cmd.Parameters.AddWithValue("@accion", "Presupuesto " + estado);
            cmd.Parameters.AddWithValue("@descripcion", "El usuario marcó el presupuesto como " + estado);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Presupuesto " + estado.ToLower() + " correctamente.");

            CargarPresupuestos();
        }
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarPresupuestos();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
