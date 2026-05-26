using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARBOLBB
{
    internal class NodoP
    {
        public Empleado Valor { get; set; }
        public NodoP Izq { get; set; }
        public NodoP Der { get; set; }
        public NodoP(Empleado valor)
        {
            Valor = valor;
            Izq = null;
            Der = null;
        }
        public override string? ToString()
        {
            return "${Valor}";
        }

    }
}
