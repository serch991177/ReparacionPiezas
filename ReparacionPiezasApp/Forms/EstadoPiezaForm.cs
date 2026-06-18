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
    public partial class EstadoPiezaForm : Form
    {
        public EstadoPiezaForm()
        {
            InitializeComponent();
            /*btnActualizar.Click += btnActualizar_Click;
            btnCerrar.Click += btnCerrar_Click;*/
            ConfigurarTabla();
            CargarEstados();
        }

        private void ConfigurarTabla()
        {
            dgvEstados.ReadOnly = true;
            dgvEstados.AllowUserToAddRows = false;
            dgvEstados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEstados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
        private void CargarEstados()
        {
            using SqlConnection cn = new Conexion().ObtenerConexion();
            cn.Open();

            string sql = @"
                SELECT
                    id_orden AS [Orden],
                    nombre_pieza AS [Pieza],
                    estado_orden AS [Estado orden],
                    estado_pieza AS [Estado pieza],
                    fecha_creacion AS [Creado],
                    fecha_actualizacion AS [Actualizado]
                FROM OrdenesReparacion
                WHERE id_usuario = @id_usuario
                ORDER BY id_orden DESC;";

            SqlCommand cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@id_usuario", SesionActual.IdUsuario);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvEstados.DataSource = dt;
        }
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarEstados();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
