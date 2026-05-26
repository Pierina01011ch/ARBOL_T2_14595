using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARBOLBB
{
    internal class ArbolBBP
    {
        private NodoP Primero;
        public ArbolBBP()
        {
            Primero = null;
        }
        public void Agrega(Empleado empleado)
        {
            Primero = AgregaRecursivo(Primero, empleado);
        }
        private NodoP AgregaRecursivo(NodoP nodo, Empleado empleado)
        {
            if (nodo==null)
            {
                return new NodoP (empleado);
            }
            if (empleado.Codigo < nodo.Valor.Codigo)
            {
                nodo.Izq = AgregaRecursivo(nodo.Izq, empleado);
            }
            else if(empleado.Codigo>nodo.Valor.Codigo)
            {
                nodo.Der = AgregaRecursivo(nodo.Der, empleado);
            }
            return nodo;
        }

        private void InOrden(NodoP nodo)//I-R-D
        {
            if (nodo != null)
            {
                InOrden(nodo.Izq);//I
                Console.WriteLine(nodo.Valor);//R
                InOrden(nodo.Der);//D
            }
        }
        public void MuestraInCodigo()
        {
            InOrden(Primero);
        }
        public void MuestraPosAntiguedad()
        {
            PosOrden(Primero);
        }
        private void PosOrden(NodoP nodo)
        {
            if (nodo != null)
            {
                PosOrden(nodo.Izq);//I
                PosOrden(nodo.Der);//D
                Console.WriteLine(nodo.Valor);//R
            }
        }
        
        public int MayoresA(int antiguedad)
        {
            return MayoresARec(Primero, antiguedad);
        }
        private int MayoresARec(NodoP nodo, int antiguedad)
        {
            if (nodo== null)
            {
                return 0;
            }
            int cant = 0;
            if (nodo.Valor.Antiguedad>antiguedad)
            {
                cant = 1;
            }
            return cant + MayoresARec(nodo.Izq, antiguedad) + MayoresARec(nodo.Der, antiguedad);
        }
        public string Penultimo()
        {
            if (Primero==null)
            {
                return "El árbol está vacío";
            }
            if (Primero.Izq==null&&Primero.Der==null)
            {
                return "El árbol solo contiene un empleado";
            }
            NodoP ant = null;
            NodoP actual = Primero;
            while (actual.Der!=null)
            {
                ant = actual;
                actual = actual.Der;
            }
            return ant.Valor.ToString();
        }
    }
}
