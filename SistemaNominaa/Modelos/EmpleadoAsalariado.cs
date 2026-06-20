using SistemaNominaa.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaNominaa.Modelos
{
    public class EmpleadoAsalariado : Empleado, IBonificable
    {
        public decimal SalarioMensual { get; set; }

        public EmpleadoAsalariado(string idEmpleado, string nombre, decimal salarioMensual)
            : base(idEmpleado, nombre)
        {
            SalarioMensual = salarioMensual;
        }

        public override decimal CalcularSalario()
        {
            return SalarioMensual;
        }

        public decimal CalcularBono()
        {
            return SalarioMensual * 0.10m; 
        }
    }
}
