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
using System.Diagnostics;
using ReparacionPiezasApp.Data;
using ReparacionPiezasApp.Sesion;

namespace ReparacionPiezasApp.Forms
{
    public partial class SolicitarQrForm : Form
    {
        private int idOrdenSeleccionada = 0;
        private int idPresupuestoSeleccionado = 0;
        public SolicitarQrForm()
        {
            InitializeComponent();
            /*dgvAprobados.CellClick += dgvAprobados_CellClick;
            btnSolicitarQr.Click += btnSolicitarQr_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnCerrar.Click += btnCerrar_Click;*/
            ConfigurarTabla();
            CargarPresupuestosAprobados();
        }
        private void ConfigurarTabla()
        {
            dgvAprobados.ReadOnly = true;
            dgvAprobados.AllowUserToAddRows = false;
            dgvAprobados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAprobados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
        private void CargarPresupuestosAprobados()
        {
            using SqlConnection cn = new Conexion().ObtenerConexion();
            cn.Open();

            string sql = @"
                SELECT 
                    p.id_presupuesto AS [Presupuesto],
                    o.id_orden AS [Orden],
                    o.nombre_pieza AS [Pieza],
                    p.monto AS [Monto],
                    p.estado_presupuesto AS [Estado]
                FROM Presupuestos p
                INNER JOIN OrdenesReparacion o ON p.id_orden = o.id_orden
                WHERE o.id_usuario = @id_usuario
                AND p.estado_presupuesto = 'Aprobado'
                ORDER BY p.id_presupuesto DESC;";

            SqlCommand cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@id_usuario", SesionActual.IdUsuario);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvAprobados.DataSource = dt;
        }

        private void dgvAprobados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            idPresupuestoSeleccionado = Convert.ToInt32(dgvAprobados.Rows[e.RowIndex].Cells["Presupuesto"].Value);
            idOrdenSeleccionada = Convert.ToInt32(dgvAprobados.Rows[e.RowIndex].Cells["Orden"].Value);
        }
        private void btnSolicitarQr_Click(object sender, EventArgs e)
        {
            if (idOrdenSeleccionada == 0)
            {
                MessageBox.Show("Seleccione una orden aprobada.");
                return;
            }

            // Cambia este número por el WhatsApp Perro.
            string telefonoTaller = "59170000000";

            string mensaje = "Hola, soy " + SesionActual.Nombre +
                             ". Ya aprobé el presupuesto de la orden #" + idOrdenSeleccionada +
                             ". Por favor envíenme el QR de pago.";

            string url = "https://wa.me/" + telefonoTaller + "?text=" + Uri.EscapeDataString(mensaje);

            RegistrarSolicitudQr();

            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
        // Registramos que el usuario solicitó QR.
        private void RegistrarSolicitudQr()
        {
            using SqlConnection cn = new Conexion().ObtenerConexion();
            cn.Open();

            string sql = @"
                INSERT INTO Pagos (id_orden, id_presupuesto, metodo_pago, estado_pago, observacion)
                VALUES (@id_orden, @id_presupuesto, 'QR WhatsApp', 'Solicitado', 'El usuario solicitó QR por WhatsApp');

                UPDATE OrdenesReparacion
                SET estado_orden = 'QR solicitado',
                    fecha_actualizacion = GETDATE()
                WHERE id_orden = @id_orden;

                INSERT INTO HistorialOrdenes (id_orden, accion, descripcion)
                VALUES (@id_orden, 'QR solicitado', 'El usuario abrió WhatsApp para solicitar QR.');";

            SqlCommand cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@id_orden", idOrdenSeleccionada);
            cmd.Parameters.AddWithValue("@id_presupuesto", idPresupuestoSeleccionado);

            cmd.ExecuteNonQuery();
        }
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarPresupuestosAprobados();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
