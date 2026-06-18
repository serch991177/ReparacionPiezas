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
    public partial class UsuarioMenuForm : Form
    {
        public UsuarioMenuForm()
        {
            InitializeComponent();
            this.Text = "Menú Usuario - " + SesionActual.Nombre;
            /*btnCrearOrden.Click += btnCrearOrden_Click;
            btnPresupuesto.Click += btnPresupuesto_Click;
            btnSolicitarQr.Click += btnSolicitarQr_Click;
            btnEstadoPieza.Click += btnEstadoPieza_Click;
            btnCerrarSesion.Click += btnCerrarSesion_Click;*/
        }
        // Abre el formulario para crear una orden de reparación.
        private void btnCrearOrden_Click(object sender, EventArgs e)
        {
            CrearOrdenForm form = new CrearOrdenForm();
            form.ShowDialog();
        }
        // Abre el formulario donde el usuario aprueba o deniega presupuesto.
        private void btnPresupuesto_Click(object sender, EventArgs e)
        {
            MisPresupuestosForm form = new MisPresupuestosForm();
            form.ShowDialog();
        }
        // Abre el formulario para pedir QR por WhatsApp perro vere si lees los comentarios hahaha
        private void btnSolicitarQr_Click(object sender, EventArgs e)
        {
            SolicitarQrForm form = new SolicitarQrForm();
            form.ShowDialog();
        }
        // Abre el formulario para revisar estado de pieza.
        private void btnEstadoPieza_Click(object sender, EventArgs e)
        {
            EstadoPiezaForm form = new EstadoPiezaForm();
            form.ShowDialog();
        }
        // Cerramos sesión y volvemos al login.
        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }
    }
}
