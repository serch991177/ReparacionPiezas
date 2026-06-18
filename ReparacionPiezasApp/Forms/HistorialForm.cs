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
    public partial class HistorialForm : Form
    {
        public HistorialForm()
        {
            InitializeComponent();
            /*btnActualizar.Click += btnActualizar_Click;
            btnCerrar.Click += btnCerrar_Click;*/
            ConfigurarTablas();
            CargarHistorialOrdenes();
            CargarHistorialUsuarios();
        }
        private void ConfigurarTablas()
        {
            dgvHistorialOrdenes.ReadOnly = true;
            dgvHistorialOrdenes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvHistorialUsuarios.ReadOnly = true;
            dgvHistorialUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void CargarHistorialOrdenes()
        {
            using SqlConnection cn = new Conexion().ObtenerConexion();
            cn.Open();

            string sql = @"
                SELECT
                    h.id_historial AS [ID],
                    h.id_orden AS [Orden],
                    h.accion AS [Acción],
                    h.descripcion AS [Descripción],
                    h.fecha AS [Fecha]
                FROM HistorialOrdenes h
                ORDER BY h.fecha DESC;";

            SqlDataAdapter da = new SqlDataAdapter(sql, cn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvHistorialOrdenes.DataSource = dt;
        }
        private void CargarHistorialUsuarios()
        {
            using SqlConnection cn = new Conexion().ObtenerConexion();
            cn.Open();

            string sql = @"
                SELECT
                    h.id_historial_usuario AS [ID],
                    u.nombre AS [Usuario],
                    u.rol AS [Rol],
                    h.accion AS [Acción],
                    h.descripcion AS [Descripción],
                    h.fecha AS [Fecha]
                FROM HistorialUsuarios h
                INNER JOIN Usuarios u ON h.id_usuario = u.id_usuario
                ORDER BY h.fecha DESC;";

            SqlDataAdapter da = new SqlDataAdapter(sql, cn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvHistorialUsuarios.DataSource = dt;
        }
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarHistorialOrdenes();
            CargarHistorialUsuarios();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
