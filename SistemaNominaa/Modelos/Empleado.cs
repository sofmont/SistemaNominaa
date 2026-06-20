using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaNominaa.Modelos
{
    public abstract class Empleado
    {
        public string IdEmpleado { get; set; }
        public string Nombre { get; set; }

        protected Empleado(string idEmpleado, string nombre)
        {
            IdEmpleado = idEmpleado;
            Nombre = nombre;
        }

        public abstract decimal CalcularSalario();
    }
}
