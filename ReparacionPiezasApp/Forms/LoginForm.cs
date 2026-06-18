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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            // Ocultamos la contraseña con asteriscos.
            txtPassword.PasswordChar = '*';
            // Conectamos los botones a sus métodos.
        }
        // Este método se ejecuta cuando presionamos el botón Ingresar.
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            // Validamos que el usuario no deje campos vacíos.
            if (txtUsuario.Text.Trim() == "" || txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese usuario y contraseña.");
                return;
            }

            try
            {
                using SqlConnection cn = new Conexion().ObtenerConexion();
                cn.Open();
                // Buscamos el usuario en la base de datos.
                string sql = @"
                    SELECT id_usuario, nombre, usuario, password, rol
                    FROM Usuarios
                    WHERE usuario = @usuario AND password = @password AND activo = 1;";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text.Trim());
                cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());
                using SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    // Guardamos los datos del usuario conectado.
                    SesionActual.IdUsuario = Convert.ToInt32(reader["id_usuario"]);
                    SesionActual.Nombre = reader["nombre"].ToString() ?? "";
                    SesionActual.Rol = reader["rol"].ToString() ?? "";
                    reader.Close();
                    RegistrarHistorialLogin();
                    MessageBox.Show("Bienvenido " + SesionActual.Nombre);
                    // Según el rol abrimos un menú diferente.
                    if (SesionActual.Rol == "Administrador")
                    {
                        AdminMenuForm admin = new AdminMenuForm();
                        admin.Show();
                        this.Hide();
                    }
                    else
                    {
                        UsuarioMenuForm usuario = new UsuarioMenuForm();
                        usuario.Show();
                        this.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar sesión: " + ex.Message);
            }
        }
        //Perro este método abre el formulario de registro
        private void btnCrearCuenta_Click(object sender, EventArgs e)
        {
            RegistroForm registro = new RegistroForm();
            registro.ShowDialog();
        }
        // Este método guarda en historial que el usuario inició sesión.
        private void RegistrarHistorialLogin()
        {
            using SqlConnection cn = new Conexion().ObtenerConexion();
            cn.Open();
            string sql = @"
                INSERT INTO HistorialUsuarios (id_usuario, accion, descripcion)
                VALUES (@id_usuario, 'Login', 'El usuario inició sesión en el sistema.');";
            SqlCommand cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@id_usuario", SesionActual.IdUsuario);
            cmd.ExecuteNonQuery();
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
