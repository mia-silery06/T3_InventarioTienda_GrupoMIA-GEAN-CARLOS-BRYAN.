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
                    MirrorProductos(); 
                    break;
                case 3:
                    BuscarProducto();
                    break;
                case 4:
                    ModificarProducto();
                    break;
                case 5:
                    InsertarProductoEnPosicion();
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

// codigo de carlos
    static void RegistrarProducto()
    {
        Console.Clear();
        Console.WriteLine("--- REGISTRAR NUEVO PRODUCTO ---");

        if (contador >= MAX)
        {
            Console.WriteLine("Error: El inventario está lleno.");
            return;
        }

        string codigoInput = "";
        while (codigoInput == "")
        {
            Console.Write("Ingrese el código del producto: ");
            codigoInput = Console.ReadLine();
            if (codigoInput == "")
            {
                Console.WriteLine("Error: El código no puede estar vacío.");
            }
        }

        Console.Write("Ingrese la descripción/nombre del producto: ");
        string nombreInput = Console.ReadLine();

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

        codigos[contador] = codigoInput;
        nombres[contador] = nombreInput;
        precios[contador] = precioInput;
        stocks[contador] = stockInput;

        contador++;
        Console.WriteLine("\n¡Producto registrado con éxito!");
    }

    static void MirrorProductos()
    {
        Console.Clear();
        Console.WriteLine("--- LISTADO DE PRODUCTOS EN INVENTARIO ---");

        if (contador == 0)
        {
            Console.WriteLine("No hay productos registrados en el sistema.");
            return;
        }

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

// CODIGO HECHO POR GEANCARLO
    static void BuscarProducto()
    {
        Console.Clear();
        Console.WriteLine("--- BUSCAR PRODUCTO POR CÓDIGO ---");
        Console.Write("Ingrese el código a buscar: ");
        string buscar = Console.ReadLine();

        int indiceEncontrado = -1;
        for (int i = 0; i < contador; i++)
        {
            // Comparación directa y simple como les enseñaron
            if (codigos[i] == buscar)
            {
                indiceEncontrado = i;
                break;
            }
        }

        if (indiceEncontrado != -1)
        {
            Console.WriteLine("\n¡Producto Encontrado!");
            Console.WriteLine($"  Nombre: {nombres[indiceEncontrado]}");
            Console.WriteLine($"  Precio: S/. {precios[indiceEncontrado]}");
            Console.WriteLine($"  Stock:  {stocks[indiceEncontrado]} unidades");
        }
        else
        {
            Console.WriteLine("\nError: El código ingresado no existe en el inventario.");
        }
    }

    static void ModificarProducto()
    {
        Console.Clear();
        Console.WriteLine("--- MODIFICAR DATOS DE UN PRODUCTO ---");
        Console.Write("Ingrese el código del producto a modificar: ");
        string buscar = Console.ReadLine();

        int indiceEncontrado = -1;
        for (int i = 0; i < contador; i++)
        {
            if (codigos[i] == buscar)
            {
                indiceEncontrado = i;
                break;
            }
        }

        if (indiceEncontrado != -1)
        {
            Console.WriteLine($"\nProducto actual: {nombres[indiceEncontrado]}");
            
            Console.Write("Ingrese el nuevo nombre/descripción: ");
            nombres[indiceEncontrado] = Console.ReadLine();

            double nuevoPrecio = -1;
            while (nuevoPrecio < 0)
            {
                Console.Write("Ingrese el nuevo precio: ");
                nuevoPrecio = double.Parse(Console.ReadLine());
                if (nuevoPrecio < 0) Console.WriteLine("Error: El precio no puede ser negativo.");
            }
            precios[indiceEncontrado] = nuevoPrecio;

            int nuevoStock = -1;
            while (nuevoStock < 0)
            {
                Console.Write("Ingrese el nuevo stock: ");
                nuevoStock = int.Parse(Console.ReadLine());
                if (nuevoStock < 0) Console.WriteLine("Error: El stock no puede ser negativo.");
            }
            stocks[indiceEncontrado] = nuevoStock;

            Console.WriteLine("\n¡Datos actualizados correctamente!");
        }
        else
        {
            Console.WriteLine("\nError: El código ingresado no existe.");
        }
    }

    static void InsertarProductoEnPosicion()
    {
        Console.Clear();
        Console.WriteLine("--- INSERTAR PRODUCTO EN POSICIÓN ESPECÍFICA ---");

        if (contador >= MAX)
        {
            Console.WriteLine("Error: Inventario lleno.");
            return;
        }

        Console.Write($"Ingrese la posición donde desea insertar (1 a {contador + 1}): ");
        int posicion = int.Parse(Console.ReadLine()) - 1; 

        if (posicion < 0 || posicion > contador)
        {
            Console.WriteLine("Error: Posición fuera de rango válido.");
            return;
        }

        Console.Write("Ingrese el código del nuevo producto: ");
        string nuevoCod = Console.ReadLine();
        Console.Write("Ingrese el nombre/descripción: ");
        string nuevoNom = Console.ReadLine();
        
        double nuevoPre = -1;
        while (nuevoPre < 0)
        {
            Console.Write("Ingrese el precio: ");
            nuevoPre = double.Parse(Console.ReadLine());
        }

        int nuevoSto = -1;
        while (nuevoSto < 0)
        {
            Console.Write("Ingrese el stock: ");
            nuevoSto = int.Parse(Console.ReadLine());
        }

        for (int i = contador; i > posicion; i--)
        {
            codigos[i] = codigos[i - 1];
            nombres[i] = nombres[i - 1];
            precios[i] = precios[i - 1];
            stocks[i] = stocks[i - 1];
        }

        codigos[posicion] = nuevoCod;
        nombres[posicion] = nuevoNom;
        precios[posicion] = nuevoPre;
        stocks[posicion] = nuevoSto;

        contador++; 
        Console.WriteLine("\n¡Producto insertado con éxito!");
    }
}