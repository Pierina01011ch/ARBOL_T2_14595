namespace ARBOLBB
{
    internal class Program
    {
        public static ArbolBPP arbolEmpleados = new ArbolBPP();
        private static object codigo;
        private static object nombre;
        private static object ambiguedad;

        public static void Main(string[] args)
        {
            int op = 0;
            do
            {
                Console.WriteLine("Caso de empleados");
                Console.WriteLine("1. Agrega: ");
                Console.WriteLine("2. Listar1: ");
                Console.WriteLine("3. Listar2: ");
                Console.WriteLine("4. Mayores de cierta antiguedad");
                Console.WriteLine("5. Penultimo");
                Console.WriteLine("6. Salir");
                Console.Write("Digite # de opción: ");
                op = int.Parse(Console.ReadLine());
                switch (op)
                {
                    case 1: arbolEmpleados.Agregar(); break;
                    case 2: arbolEmpleados.MuestraInCodigo(); break;
                    case 3: arbolEmpleados.MuestraPosCodigo(); break;
                    case 4: arbolEmpleados.MayoresA(); break;
                    case 5: Console.WriteLine("Saliste del sw"); break;
                    default: Console.WriteLine("Digite # opción correcta"); break;
                }
            } while (op != 6);
            Console.ReadKey();
        }
        static void Agregar()
        {
            Console.Write("Agregue los datos del empleado: ");
            int edad = int.Parse(Console.ReadLine());
            arbolEmpleados.Agregar(codigo, nombre, ambiguedad);
        }
        static void MuestraInCodigo()
        {
            arbolEmpleados.MuestraInCodigo();
        }
        static void MuestraPosCodigo()
        {
            arbolEmpleados.MuestraPosCodigo();
        }
        static void MayoresA()
        {
            arbolEmpleados.MayoresA();
        }

    }
}

