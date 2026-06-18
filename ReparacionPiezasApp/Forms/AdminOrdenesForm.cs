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
    public partial class AdminOrdenesForm : Form
    {
        public AdminOrdenesForm()
        {
            InitializeComponent();
            /*btnActualizar.Click += btnActualizar_Click;
            btnCerrar.Click += btnCerrar_Click;*/
            ConfigurarTabla();
            CargarOrdenes();
        }
        // Configuramos la tabla para que se vea ordenada.
        private void ConfigurarTabla()
        {
            dgvOrdenes.ReadOnly = true;
            dgvOrdenes.AllowUserToAddRows = false;
            dgvOrdenes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrdenes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        // Cargamos todas las órdenes de reparación.
        private void CargarOrdenes()
        {
            using SqlConnection cn = new Conexion().ObtenerConexion();
            cn.Open();

            string sql = @"
                SELECT 
                    o.id_orden AS [Orden],
                    u.nombre AS [Cliente],
                    u.celular AS [Celular],
                    m.nombre AS [Material],
                    o.nombre_pieza AS [Pieza],
                    o.descripcion_pieza AS [Descripción],
                    o.estado_orden AS [Estado orden],
                    o.estado_pieza AS [Estado pieza],
                    o.fecha_creacion AS [Fecha]
                FROM OrdenesReparacion o
                INNER JOIN Usuarios u ON o.id_usuario = u.id_usuario
                INNER JOIN Materiales m ON o.id_material = m.id_material
                ORDER BY o.id_orden DESC;";

            SqlDataAdapter da = new SqlDataAdapter(sql, cn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvOrdenes.DataSource = dt;
        }
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarOrdenes();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
