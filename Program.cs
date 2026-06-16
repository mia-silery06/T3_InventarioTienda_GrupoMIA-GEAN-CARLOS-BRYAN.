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
                    BuscarProducto();
                    break;
                case 4:
                    ModificarProducto();
                    break;
                case 5:
                    InsertarProductoEnPosicion();
                    break;
                case 6:
                    EliminarProducto();
                    break;
                case 7:
                    OrdenarPorBurbuja();
                    break;
                case 8:
                    MostrarResumenEstadistico();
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

//CODIGO HECHO POR CARLOS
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
        }

        int stockInput = -1;
        while (stockInput < 0)
        {
            Console.Write("Ingrese el stock inicial: ");
            stockInput = int.Parse(Console.ReadLine());
        }

        codigos[contador] = codigoInput;
        nombres[contador] = nombreInput;
        precios[contador] = precioInput;
        stocks[contador] = stockInput;

        contador++;
        Console.WriteLine("\n¡Producto registrado con éxito!");
    }

    static void MostrarProductos()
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
//CODIGO DE GEAN
    static void BuscarProducto()
    {
        Console.Clear();
        Console.WriteLine("--- BUSCAR PRODUCTO POR CÓDIGO ---");
        Console.Write("Ingrese el código a buscar: ");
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
            Console.WriteLine("\n¡Producto Encontrado!");
            Console.WriteLine($"  Nombre: {nombres[indiceEncontrado]}");
            Console.WriteLine($"  Precio: S/. {precios[indiceEncontrado]}");
            Console.WriteLine($"  Stock:  {stocks[indiceEncontrado]} unidades");
        }
        else
        {
            Console.WriteLine("\nError: El código ingresado no existe.");
        }
    }

    static void ModificarProducto()
    {
        Console.Clear();
        Console.WriteLine("--- MODIFICAR DATOS DE UN PRODUCTO ---");
        Console.Write("Ingrese el código del producto a modificar: ");
        string buscar = Console.ReadLine().Trim();

        int indiceEncontrado = -1;
        for (int i = 0; i < contador; i++)
        {
            if (codigos[i]== buscar)
            {
                indiceEncontrado = i;
                break;
            }
        }

        if (indiceEncontrado != -1)
        {
            Console.WriteLine($"\nProducto actual: {nombres[indiceEncontrado]}");
            Console.Write("Ingrese el nuevo nombre: ");
            nombres[indiceEncontrado] = Console.ReadLine();

            double nuevoPrecio = -1;
            while (nuevoPrecio < 0)
            {
                Console.Write("Ingrese el nuevo precio: ");
                nuevoPrecio = double.Parse(Console.ReadLine());
            }
            precios[indiceEncontrado] = nuevoPrecio;

            int nuevoStock = -1;
            while (nuevoStock < 0)
            {
                Console.Write("Ingrese el nuevo stock: ");
                nuevoStock = int.Parse(Console.ReadLine());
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
        Console.WriteLine("--- INSERTAR PRODUCTO EN POSICIÓN ---");

        if (contador >= MAX)
        {
            Console.WriteLine("Error: Inventario lleno.");
            return;
        }

        Console.Write($"Ingrese la posición (1 a {contador + 1}): ");
        int posicion = int.Parse(Console.ReadLine()) - 1;

        if (posicion < 0 || posicion > contador)
        {
            Console.WriteLine("Error: Posición fuera de rango.");
            return;
        }

        Console.Write("Ingrese el código: ");
        string nuevoCod = Console.ReadLine().Trim();
        Console.Write("Ingrese el nombre: ");
        string nuevoNom = Console.ReadLine();
        Console.Write("Ingrese el precio: ");
        double nuevoPre = double.Parse(Console.ReadLine());
        Console.Write("Ingrese el stock: ");
        int nuevoSto = int.Parse(Console.ReadLine());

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

//codigo bryan
    static void EliminarProducto()
    {
        Console.Clear();
        Console.WriteLine("--- ELIMINAR UN PRODUCTO ---");

        if (contador == 0)
        {
            Console.WriteLine("No hay productos para eliminar.");
            return;
        }

        Console.Write("Ingrese el código del producto a eliminar: ");
        string buscar = Console.ReadLine().Trim();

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
            // Algoritmo de desplazamiento hacia la izquierda para borrar el elemento
            for (int i = indiceEncontrado; i < contador - 1; i++)
            {
                codigos[i] = codigos[i + 1];
                nombres[i] = nombres[i + 1];
                precios[i] = precios[i + 1];
                stocks[i] = stocks[i + 1];
            }

            // Limpiamos la última posición que ahora queda libre
            codigos[contador - 1] = null;
            nombres[contador - 1] = null;
            precios[contador - 1] = 0;
            stocks[contador - 1] = 0;

            contador--; // Restamos 1 al total de productos reales
            Console.WriteLine("\n¡Producto eliminado exitosamente del inventario!");
        }
        else
        {
            Console.WriteLine("\nError: El código ingresado no existe.");
        }
    }

//codigo bryan
    static void OrdenarPorBurbuja()
    {
    
        Console.WriteLine("--- ORDENAR ELEMENTOS POR MÉTODO BURBUJA ---");

        if (contador < 2)
        {
            Console.WriteLine("No hay suficientes productos para ordenar.");
            return;
        }

        
        for (int i = 0; i < contador - 1; i++)
        {
            for (int j = 0; j < contador - 1 - i; j++)
            {
                
                if (nombres[j].CompareTo(nombres[j + 1]) > 0)
                {
                   
                    string tempCod = codigos[j];
                    codigos[j] = codigos[j + 1];
                    codigos[j + 1] = tempCod;

                   
                    string tempNom = nombres[j];
                    nombres[j] = nombres[j + 1];
                    nombres[j + 1] = tempNom;

                    
                    double tempPre = precios[j];
                    precios[j] = precios[j + 1];
                    precios[j + 1] = tempPre;

                    
                    int tempSto = stocks[j];
                    stocks[j] = stocks[j + 1];
                    stocks[j + 1] = tempSto;
                }
            }
        }

        Console.WriteLine("\n¡Productos ordenados alfabéticamente por nombre con éxito!");
        Console.WriteLine("Use la Opción 2 del menú para ver el nuevo orden.");
    }

 //codigo bryan
    static void ShowResumenEstadistico() 
    {
        MostrarResumenEstadistico();
    }

    static void MostrarResumenEstadistico()
    {
        Console.Clear();
        Console.WriteLine("--- RESUMEN DEL CONJUNTO DE DATOS ---");

        if (contador == 0)
        {
            Console.WriteLine("No hay datos suficientes para generar un resumen.");
            return;
        }

        double sumaPrecios = 0;
        int sumaStock = 0;
        double precioMaximo = precios[0];
        string productoMasCaro = nombres[0];

        
        for (int i = 0; i < contador; i++)
        {
            sumaPrecios += precios[i];
            sumaStock += stocks[i];

            if (precios[i] > precioMaximo)
            {
                precioMaximo = precios[i];
                productoMasCaro = nombres[i];
            }
        }

        double promedioPrecios = sumaPrecios / contador;

        Console.WriteLine($"Total de tipos de productos registrados: {contador}");
        Console.WriteLine($"Total de unidades en stock general:     {sumaStock} unidades");
        Console.WriteLine($"Precio promedio de los productos:        S/. {promedioPrecios:F2}");
        Console.WriteLine($"Producto más costoso del inventario:    {productoMasCaro} (S/. {precioMaximo:F2})");
    }
}
//Declaramos que el presente trabajo fue desarrollado por los integrantes del
//equipo coformado por mia, bryan, gean y carlos, sin generación de código, informe o solución mediante
//herramientas de inteligencia artificial generativa. El historial de GitHub
//refleja nuestro proceso de trabajo y participación.
//profesor dany tambien he agregado algunos comentarios a la programación para que sea más ordenado y profesional atte: mia :))