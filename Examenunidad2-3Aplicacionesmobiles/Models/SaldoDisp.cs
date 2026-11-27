using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examenunidad2_3Aplicacionesmobiles.Models
{
    internal class SaldoDisp
    {
        public double IngresoMens { get; set; }
        public double GastosFig { get; set; }

        public double GastosVar { get; set; }

        public double SaldoDisponible => IngresoMens - (GastosFig + GastosVar);

        public double Rendimiento() => ( SaldoDisponible / IngresoMens) * 100;
    }
}
