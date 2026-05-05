using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GimnasioAtlasGestionEmpleados.Models
{
    public class Empleado
    {
        public int IdEmpleado { get; set; }

        // ===== Datos personales =====
        public string PrimerNombre { get; set; }
        public string SegundoNombre { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }
        public string Sexo { get; set; }

        // ===== Datos laborales =====
        public string FechaIngreso { get; set; }  // yyyy-MM-dd
        public double Pago { get; set; }          // Pago por hora

        // ===== Campos calculados o auxiliares =====
        public string NombreCompleto
        {
            get
            {
                return $"{PrimerNombre} {SegundoNombre} {PrimerApellido} {SegundoApellido}".Replace("  ", " ").Trim();
            }
        }

        public override string ToString()
        {
            return $"{IdEmpleado}: {NombreCompleto}";
        }


    }
}
