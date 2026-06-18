using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReparacionPiezasApp.Sesion;

namespace ReparacionPiezasApp.Forms
{
    public partial class AdminMenuForm : Form
    {
        public AdminMenuForm()
        {
            InitializeComponent();
            this.Text = "Menú Administrador - " + SesionActual.Nombre;
            /*btnVerOrdenes.Click += btnVerOrdenes_Click;
            btnPresupuesto.Click += btnPresupuesto_Click;
            btnActualizarEstado.Click += btnActualizarEstado_Click;
            btnHistorial.Click += btnHistorial_Click;
            btnCerrarSesion.Click += btnCerrarSesion_Click;*/
        }

        private void btnVerOrdenes_Click(object sender, EventArgs e)
        {
            AdminOrdenesForm form = new AdminOrdenesForm();
            form.ShowDialog();
        }

        private void btnPresupuesto_Click(object sender, EventArgs e)
        {
            AdminPresupuestoForm form = new AdminPresupuestoForm();
            form.ShowDialog();
        }

        private void btnActualizarEstado_Click(object sender, EventArgs e)
        {
            AdminEstadoForm form = new AdminEstadoForm();
            form.ShowDialog();
        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {
            HistorialForm form = new HistorialForm();
            form.ShowDialog();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }
    }
}
