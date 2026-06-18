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
    public partial class RegistroForm : Form
    {
        public RegistroForm()
        {
            InitializeComponent();
            txtPassword.PasswordChar = '*';
            /*btnRegistrar.Click += btnRegistrar_Click;
            btnCerrar.Click += btnCerrar_Click;*/
        }
        // Este método registra un nuevo usuario normal.
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "" || txtUsuario.Text.Trim() == "" || txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Complete los campos obligatorios.");
                return;
            }

            try
            {
                using SqlConnection cn = new Conexion().ObtenerConexion();
                cn.Open();
                string sql = @"
                    INSERT INTO Usuarios (nombre, celular, usuario, password, rol)
                    VALUES (@nombre, @celular, @usuario, @password, 'Usuario');

                    DECLARE @nuevoId INT = SCOPE_IDENTITY();

                    INSERT INTO HistorialUsuarios (id_usuario, accion, descripcion)
                    VALUES (@nuevoId, 'Registro', 'El usuario creó una cuenta en el sistema.');";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@celular", txtCelular.Text.Trim());
                cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text.Trim());
                cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());
                cmd.ExecuteNonQuery();
                MessageBox.Show("Usuario registrado correctamente.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar: " + ex.Message);
            }
        }
        // Cerramos el formulario de registro.
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
