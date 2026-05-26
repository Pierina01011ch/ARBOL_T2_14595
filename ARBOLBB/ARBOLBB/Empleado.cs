using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARBOLBB
{
    internal class Empleado
    {
        public int Codigo { get; set; }
        public string? Nombre { get; set; }
        public int Ambiguedad { get; set; }
        public Empleado(int codigo, string nombre, int ambiguedad)
        {
            codigo = Codigo;
            nombre = Nombre;
            ambiguedad = Ambiguedad;

        }
        public override string ToString()
        {
            return $"{Codigo}, {Nombre}, {Ambiguedad}";
        }
    }
}
