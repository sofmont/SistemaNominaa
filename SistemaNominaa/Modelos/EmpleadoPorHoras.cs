using SistemaNominaa.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaNominaa.Modelos
{
    public class EmpleadoPorHoras : Empleado, IBonificable
    {
        public int HorasTrabajadas { get; set; }
        public decimal PagoPorHora { get; set; }

        public EmpleadoPorHoras(string idEmpleado, string nombre, int horasTrabajadas, decimal pagoPorHora)
            : base(idEmpleado, nombre)
        {
            HorasTrabajadas = horasTrabajadas;
            PagoPorHora = pagoPorHora;
        }

        public override decimal CalcularSalario()
        {
            return HorasTrabajadas * PagoPorHora;
        }

        public decimal CalcularBono()
        {
            return HorasTrabajadas > 40 ? 500.00m : 0.00m; 
        }
    }
}
