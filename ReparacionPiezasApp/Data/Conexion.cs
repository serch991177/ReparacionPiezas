using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace ReparacionPiezasApp.Data
{
    public class Conexion{
        // Esta cadena indica a C# dónde está la base de datos.
        // SQLEXPRESS es el servidor local de SQL Server.
        private string cadena = "Server=.\\SQLEXPRESS;Database=ReparacionPiezasDB;Trusted_Connection=True;TrustServerCertificate=True;";
        // Este método devuelve una conexión lista para usar.
        public SqlConnection ObtenerConexion(){
            return new SqlConnection(cadena);
        }
    }
}
