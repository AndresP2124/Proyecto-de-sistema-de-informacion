using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GimnasioAtlasGestionEmpleados.Models
{
    public class Tarea
    {
        public int IdTarea { get; set; }
        public int IdEmpleado { get; set; }
        public string Descripcion { get; set; }
        public string Fecha { get; set; }       // "yyyy-MM-dd"
        public string HoraInicio { get; set; }  // "HH:mm"
        public string HoraFin { get; set; }     // "HH:mm"
        public string Estado { get; set; }      // Pendiente, Completada

        // Auxiliar para mostrar en UI
        public string NombreEmpleado { get; set; }
    }
}
