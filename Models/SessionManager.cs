using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GimnasioAtlasGestionEmpleados.Models
{
    public static class SessionManager
    {
        // Se activa al ingresar con AdminAtlas
        public static bool IsMainAuthenticated { get; set; } = false;

        // Se activa al ingresar con AdminAtlas01 (permite abrir formularios sensibles)
        public static bool IsSectionAuthenticated { get; set; } = false;

        // Opcional: nombre del usuario activo (puedes usarlo para mostrar en el UI)
        public static string CurrentUser { get; set; } = null;

        // Cierra todas las sesiones
        public static void Logout()
        {
            IsMainAuthenticated = false;
            IsSectionAuthenticated = false;
            CurrentUser = null;
        }
    }
}
