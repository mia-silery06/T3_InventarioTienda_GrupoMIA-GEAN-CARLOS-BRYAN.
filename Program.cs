using System;

class Program
{
    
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
            Console.Clear();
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
            
            opcion = int.Parse(Console.ReadLine());
            
            switch (opcion)
            {
                case 1:
                    RegistrarProducto();
                    break;
                case 2:
                    MostrarProductos();
                    break;
                case 3:
                    Console.WriteLine("\n[Opción en desarrollo por Bryan]");
                    break;
                case 4:
                    Console.WriteLine("\n[Opción en desarrollo por Bryan]");
                    break;
                case 5:
                    Console.WriteLine("\n[Opción en desarrollo por Bryan]");
                    break;
                case 6:
                    Console.WriteLine("\n[Opción en desarrollo por Gean]");
                    break;
                case 7:
                    Console.WriteLine("\n[Opción en desarrollo por Gean]");
                    break;
                case 8:
                    Console.WriteLine("\n[Opción en desarrollo por Gean]");
                    break;
                case 9:
                    Console.WriteLine("\nSaliendo del sistema... ¡Gracias!");
                    break;
                default:
                    Console.WriteLine("\nOpción no válida. Intente de nuevo.");
                    break;
            }

            if (opcion != 9)
            {
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }
    }

  
    // CÓDIGO DE CARLOS

    static void RegistrarProducto()
    {
        Console.Clear();
        Console.WriteLine("--- REGISTRAR NUEVO PRODUCTO ---");

        // Validación de Capacidad Máxima
        if (contador >= MAX)
        {
            Console.WriteLine("Error: El inventario está lleno. No se pueden agregar más productos.");
            return;
        }

        // Validación de Código No Vacío
        string codigoInput = "";
        while (codigoInput == "")
        {
            Console.Write("Ingrese el código del producto: ");
            codigoInput = Console.ReadLine().Trim();
            if (codigoInput == "")
            {
                Console.WriteLine("Error: El código no puede estar vacío.");
            }
        }

        Console.Write("Ingrese la descripción/nombre del producto: ");
        string nombreInput = Console.ReadLine();

        // Validación de Precio No Negativo
        double precioInput = -1;
        while (precioInput < 0)
        {
            Console.Write("Ingrese el precio del producto: ");
            precioInput = double.Parse(Console.ReadLine());
            if (precioInput < 0)
            {
                Console.WriteLine("Error: El precio no puede ser negativo.");
            }
        }

        // Validación de Cantidad/Stock No Negativo! :)
        int stockInput = -1;
        while (stockInput < 0)
        {
            Console.Write("Ingrese el stock inicial: ");
            stockInput = int.Parse(Console.ReadLine());
            if (stockInput < 0)
            {
                Console.WriteLine("Error: El stock no puede ser negativo.");
            }
        }

        // Guardar los datos validados en los arreglos usando el contador como índice
        codigos[contador] = codigoInput;
        nombres[contador] = nombreInput;
        precios[contador] = precioInput;
        stocks[contador] = stockInput;

        // Aumentar el contador de productos registrados
        contador++;
        Console.WriteLine("\n¡Producto registrado con éxito!");
    }

    
    // CÓDIGO DE CARLOS
    
    static void MostrarProductos()
    {
        Console.Clear();
        Console.WriteLine("--- LISTADO DE PRODUCTOS EN INVENTARIO ---");

        if (contador == 0)
        {
            Console.WriteLine("No hay productos registrados en el sistema.");
            return;
        }

        // Recorrer los arreglos en paralelo usando el contador real
        for (int i = 0; i < contador; i++)
        {
            Console.WriteLine($"Producto [{i + 1}]");
            Console.WriteLine($"  Código: {codigos[i]}");
            Console.WriteLine($"  Nombre: {nombres[i]}");
            Console.WriteLine($"  Precio: S/. {precios[i]}");
            Console.WriteLine($"  Stock:  {stocks[i]} unidades");
            Console.WriteLine("----------------------------------------");
        }
    }
}