using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto_parqueadero
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Mostrar primero login
            login loginForm = new login();
            Application.Run(loginForm);

            // Si se inició sesión correctamente, abrir menú principal
            if (!string.IsNullOrEmpty(SesionUsuario.UsuarioActual))
            {
                Application.Run(new fmr_parquedero());
            }
        }
    }
}
