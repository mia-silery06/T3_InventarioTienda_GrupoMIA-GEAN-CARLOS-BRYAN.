using System;

class Program
{
    // DEFINIMOS LA CAPACIDAD MÁXIMA Y LOS ARREGLOS EN PARALELO
    const int MAX = 100;
    static string[] codigos = new string[MAX];
    static string[] nombres = new string[MAX];
    static double[] precios = new double[MAX];
    static int[] stocks = new int[MAX];
    
    
    static int contador = 0;

    static void Main(string[] args)
    {
        int opcion = 0;

        while (opcion != 9)
        {
            
            Console.WriteLine("========================================");
            Console.WriteLine("   SISTEMA DE INVENTARIO - TIENDA");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Registrar elementos.");
            Console.WriteLine("2. Mostrar todos los elementos.");
            Console.WriteLine("3. Buscar elemento por código.");
            Console.WriteLine("4. Modificar los datos de un elemento.");
            Console.WriteLine("5. Insertar un elemento en una posición específica.");
            Console.WriteLine("6. Eliminar un elemento.");
            Console.WriteLine("7. Ordenar elementos usando el método burbuja.");
            Console.WriteLine("8. Mostrar resumen del conjunto de datos.");
            Console.WriteLine("9. Salir del sistema.");
            Console.WriteLine("========================================");
            Console.Write("Seleccione una opción (1-9): ");
            
            opcion = int.Parse(Console.ReadLine()!);
            
            switch (opcion)
            {
                case 9:
                    Console.WriteLine("Saliendo del sistema... ¡Gracias!");
                    break;
                default:
                    Console.WriteLine("Opción en desarrollo.");
                    break;
            }

            if (opcion != 9)
            {
                Console.WriteLine("Presione cualquier tecla para continuar");
                Console.ReadKey();
            }
        }
    }
}