using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARBOLBB
{
    internal class ArbolBBP
    {
        private NodoP? primero;
        public ArbolBBP()
        {
            Raiz = null;
        }
        private NodoP Raiz { get; set; }
        public void Agregar(int codigo, string nombre, int ambiguedad)
        {
            Empleado e = new Empleado(codigo, nombre, ambiguedad);
            NodoP nuevo = new NodoP(e);
            NodoP tmp = Raiz;
            while (tmp != null)
            {
                if (nuevo.Valor.Codigo > tmp.Valor.Codigo)
                {
                    tmp = tmp.Der;
                }
                else if (nuevo.Valor.Codigo < tmp.Valor.Codigo)
                {
                    tmp = tmp.Izq;
                }
                else
                {
                    return;
                }
            }
            tmp = nuevo;

            Console.WriteLine(Raiz);
        }
        public void Insertar(int codigo, string nombre, int ambiguedad)
        {
            Raiz = InsertarRecursivo(Raiz, codigo, nombre, ambiguedad);
        }
        private NodoP InsertarRecursivo(NodoP dato, int codigo, string nombre, int ambiguedad)
        {
            if (dato == null)
            {
                Empleado e = new Empleado(codigo, nombre, ambiguedad);
                return new NodoP(e);
            }
            else if (codigo < dato.Valor.Codigo)
            {
                dato.Izq = InsertarRecursivo(dato.Izq, codigo, nombre, ambiguedad);
            }
            else if (codigo > dato.Valor.Codigo)
            {
                dato.Der = InsertarRecursivo(dato.Der, codigo, nombre, ambiguedad);
            }
            return dato;
        }

        private void MuestraInCodigo(NodoP codigo)//I-R-D
        {
            if (codigo != null)
            {
                MuestraInCodigo(codigo.Izq);//I
                Console.Write(codigo.Valor + " ");//R
                MuestraInCodigo(codigo.Der);//D
            }
        }
        public void MuestraInCodigo()
        {
            MuestraInCodigo(Raiz);
            Console.WriteLine();
        }
        private void MuestraPosAntiguedad(NodoP antiguedad)
        {
            if (antiguedad != null)
            {
                MuestraInCodigo(antiguedad.Izq);//I
                MuestraInCodigo(antiguedad.Der);//D
                Console.Write(antiguedad.Valor + " ");//R
            }
        }
        public void MuestraPosAntiguedad()
        {
            MuestraPosAntiguedad(Raiz);
            Console.WriteLine();
        }
        public void MayoresA()
        {
            MayoresARec(Raiz);
        }
        private int MayoresARec(NodoP antiguedad)
        {
            if (antiguedad != null)
            {
                int d = MayoresARec(antiguedad.Der);
                if (d)
                {
                    Console.Write(antiguedad.Valor + " ");
                }
                return false;
                MayoresARec(antiguedad.Izq);
            }
            return true;
        }
    }
}
