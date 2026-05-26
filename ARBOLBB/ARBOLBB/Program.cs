namespace ARBOLBB
{
    internal class Program
    {
        public static ArbolBBP arbolEmpleados = new ArbolBBP();

        public static void Main(string[] args)
        {
            int op;
            do
            {
                Console.WriteLine("\n---Árbol de empleados---");
                Console.WriteLine("1. Agrega ");
                Console.WriteLine("2. Listar1 ");
                Console.WriteLine("3. Listar2 ");
                Console.WriteLine("4. Mayores de cierta antiguedad");
                Console.WriteLine("5. Penúltimo");
                Console.WriteLine("6. Salir");
                Console.Write("Digite # de opción: ");
                op = int.Parse(Console.ReadLine());
                switch (op)
                {
                    case 1:
                        Console.Write("Código: ");
                        int codigo = int.Parse(Console.ReadLine());
                        Console.Write("Nombre: ");
                        string nombre = Console.ReadLine();
                        Console.Write("Antiguedad: ");
                        int antiguedad = int.Parse(Console.ReadLine());
                        Empleado e = new Empleado(codigo, nombre, antiguedad);
                        arbolEmpleados.Agrega(e);
                        Console.WriteLine("Empleado agregado");
                        break;
                    case 2:
                        Console.WriteLine("\n---Lista InOrden---");
                        arbolEmpleados.MuestraInCodigo();
                        break;
                    case 3:
                        Console.WriteLine("\n---Lista PosOrden---");
                        arbolEmpleados.MuestraPosAntiguedad();
                        break;
                    case 4:
                        Console.Write("Digitar antiguedad: ");
                        int a = int.Parse(Console.ReadLine());
                        int cant = arbolEmpleados.MayoresA(a);
                        Console.WriteLine("Cantidad mayor: "+cant);
                        break;
                    case 5: 
                        Console.WriteLine("\nPenúltimo empleado");
                        Console.WriteLine(arbolEmpleados.Penultimo());
                        break;
                    case 6:
                        Console.WriteLine("Saliste del sw");
                        break;
                    default: Console.WriteLine("Digite # opción correcta"); break;
                }
            } while (op != 6);
            Console.ReadKey();
        }
    }
}

