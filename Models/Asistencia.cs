using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GimnasioAtlasGestionEmpleados.Models
{
    public class Asistencia
    {
        public int IdAsistencia { get; set; }
        public int IdEmpleado { get; set; }
        public string Fecha { get; set; }        // "yyyy-MM-dd"
        public string HoraEntrada { get; set; }  // "HH:mm"
        public string HoraSalida { get; set; }   // "HH:mm"

        // Solo para UI: no se guarda en la base de datos
        public string HorasTrabajadasStr { get; set; }

        // Auxiliar para mostrar en el grid
        public string NombreEmpleado { get; set; }

    }
}

