using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReparacionPiezasApp.Sesion
{
    public static class SesionActual{
        // Guardamos el id del usuario que inició sesión.
        public static int IdUsuario { get; set; }
        // Guardamos el nombre para mostrarlo en menús.
        public static string Nombre { get; set; } = "";
        // Guardamos el rol para saber si entra al menú de usuario o administrador.
        public static string Rol { get; set; } = "";
    }
}
