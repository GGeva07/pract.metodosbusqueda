using System;
using System.IO;
using System.Linq;

namespace PracticaMetodosBusqueda
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine(" MENU DE BUSQUEDA ");
                Console.WriteLine("1 Asistencia Secuencial");
                Console.WriteLine("2 Producto Agotado Secuencial");
                Console.WriteLine("3 Nota Binaria");
                Console.WriteLine("4 Descuento Binaria");
                Console.WriteLine("5 Cedula Masiva Externa");
                Console.WriteLine("0 Salir");
                Console.Write("Opcion ");

                string? opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        VerificarAsistencia();
                        break;
                    case "2":
                        RevisarProductoAgotado();
                        break;
                    case "3":
                        BuscarCalificacion();
                        break;
                    case "4":
                        ValidarCodigoDescuento();
                        break;
                    case "5":
                        VerificarClienteMasivo();
                        break;
                    case "0":
                        Console.WriteLine("Adios");
                        return;
                    default:
                        Console.WriteLine("Opcion invalida");
                        Console.ReadKey();
                        break;
                }
            }
        }

        #region PARTE I - Busqueda Secuencial

        // Verificar asistencia en lista
        static void VerificarAsistencia()
        {
            Console.Clear();
            Console.WriteLine(" Asistencia ");

            string[] nombres = { "Ana", "Carlos", "David", "Eva", "Fernando", "Gabriela", "Hugo", "Isabel", "Juan", "Laura" };

            Console.WriteLine("Estudiantes " + string.Join(" ", nombres));
            Console.Write("Nombre a buscar ");
            string? nombreBuscado = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nombreBuscado))
            {
                Console.WriteLine("Invalido");
            }
            else
            {
                // Se recorre el arreglo elemento por elemento desde el indice 0 hasta el final
                // Es ideal para listas desordenadas o de tamano pequeno
                bool encontrado = false;
                for (int i = 0; i < nombres.Length; i++)
                {
                    // Comparamos el elemento actual con el valor buscado
                    if (nombres[i].Equals(nombreBuscado, StringComparison.OrdinalIgnoreCase))
                    {
                        encontrado = true; // Se encontro la coincidencia
                        break;             // Rompemos el ciclo inmediatamente para evitar iteraciones innecesarias
                    }
                }

                if (encontrado)
                {
                    Console.WriteLine("Presente");
                }
                else
                {
                    Console.WriteLine("Ausente");
                }
            }

            Console.WriteLine("\nPresione una tecla");
            Console.ReadKey();
        }

        // Revisar si un producto esta agotado
        static void RevisarProductoAgotado()
        {
            Console.Clear();
            Console.WriteLine(" Producto Agotado ");

            string[] agotados = { "Laptop", "Teclado Mecanico", "Mouse Inalambrico", "Monitor 4K", "Auriculares Bluetooth" };

            Console.WriteLine("Agotados " + string.Join(" ", agotados));
            Console.Write("Producto ");
            string? productoBuscado = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(productoBuscado))
            {
                Console.WriteLine("Invalido");
            }
            else
            {

                // Se revisa secuencialmente cada posicion Si coincide guardamos el indice actual y paramos
                int posicion = -1; // -1 indica que por defecto no se ha encontrado
                for (int i = 0; i < agotados.Length; i++)
                {
                    // Comparamos el valor de la posicion actual
                    if (agotados[i].Equals(productoBuscado, StringComparison.OrdinalIgnoreCase))
                    {
                        posicion = i; // Almacenamos el indice donde fue encontrado
                        break;        // Detenemos la busqueda
                    }
                }

                if (posicion != -1)
                {
                    Console.WriteLine($"Agotado Posicion {posicion}");
                }
                else
                {
                    Console.WriteLine("Disponible no esta agotado");
                }
            }

            Console.WriteLine("\nPresione una tecla");
            Console.ReadKey();
        }

        #endregion

        #region PARTE II - Busqueda Binaria

        //Buscar calificacion especifica
        static void BuscarCalificacion()
        {
            Console.Clear();
            Console.WriteLine(" Nota ");

            double[] notas = { 3.5, 4.0, 5.5, 6.0, 7.2, 8.0, 8.5, 9.0, 9.5, 10.0 };

            Console.WriteLine("Notas " + string.Join(" ", notas));
            Console.Write("Nota a buscar ");
            string? entrada = Console.ReadLine();

            if (double.TryParse(entrada, out double notaBuscada))
            {
                // Requiere que el arreglo este obligatoriamente ordenado
                // Divide repetidamente el rango de busqueda a la mitad reduciendo drasticamente el tiempo de ejecucion
                int inicio = 0;
                int fin = notas.Length - 1;
                int posicion = -1;

                while (inicio <= fin)
                {
                    // Calculamos el indice medio para dividir el rango
                    int medio = inicio + (fin - inicio) / 2;

                    // Evaluamos el elemento central con tolerancia para numeros flotantes
                    if (Math.Abs(notas[medio] - notaBuscada) < 0.001)
                    {
                        posicion = medio; // Encontrado
                        break;
                    }
                    else if (notas[medio] < notaBuscada)
                    {
                        // Si la nota del medio es menor descartamos la mitad izquierda
                        inicio = medio + 1;
                    }
                    else
                    {
                        // Si la nota del medio es mayor descartamos la mitad derecha
                        fin = medio - 1;
                    }
                }

                if (posicion != -1)
                {
                    Console.WriteLine($"Encontrada Indice {posicion}");
                }
                else
                {
                    Console.WriteLine("No encontrada");
                }
            }
            else
            {
                Console.WriteLine("Entrada invalida");
            }

            Console.WriteLine("\nPresione una tecla");
            Console.ReadKey();
        }

        // Validacion de codigo de descuento
        static void ValidarCodigoDescuento()
        {
            Console.Clear();
            Console.WriteLine(" Descuento ");

            int[] codigosDescuento = { 1002, 2045, 3099, 4120, 5500, 6789, 7321, 8999, 9050, 9999 };

            Console.WriteLine("Codigos " + string.Join(" ", codigosDescuento));
            Console.Write("Codigo ");
            string? entrada = Console.ReadLine();

            if (int.TryParse(entrada, out int codigoBuscado))
            {
                // Divide el arreglo ordenado a la mitad en cada paso Complejidad de O log N
                int inicio = 0;
                int fin = codigosDescuento.Length - 1;
                int posicion = -1;

                while (inicio <= fin)
                {
                    int medio = inicio + (fin - inicio) / 2;

                    if (codigosDescuento[medio] == codigoBuscado)
                    {
                        posicion = medio; // Codigo encontrado
                        break;
                    }
                    else if (codigosDescuento[medio] < codigoBuscado)
                    {
                        // Descartamos la primera mitad
                        inicio = medio + 1;
                    }
                    else
                    {
                        // Descartamos la segunda mitad
                        fin = medio - 1;
                    }
                }

                if (posicion != -1)
                {
                    Console.WriteLine("Codigo Valido");
                }
                else
                {
                    Console.WriteLine("Codigo Invalido");
                }
            }
            else
            {
                Console.WriteLine("Codigo no valido");
            }

            Console.WriteLine("\nPresione una tecla");
            Console.ReadKey();
        }

        #endregion

        #region PARTE III - Busqueda Externa

        // Verificar existencia de un cliente en registro masivo
        static void VerificarClienteMasivo()
        {
            Console.Clear();
            Console.WriteLine(" Cedula Masiva Externa ");

            string archivoCedulas = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cedulas.txt");
            
            if (!File.Exists(archivoCedulas))
            {
                Console.WriteLine("Creando base de datos 2000 registros");
                Random rnd = new Random(42);
                int cedulaInicial = 10000000;
                using (StreamWriter sw = new StreamWriter(archivoCedulas))
                {
                    for (int i = 0; i < 2000; i++)
                    {
                        cedulaInicial += rnd.Next(1, 100);
                        sw.WriteLine(cedulaInicial);
                    }
                }
            }

            Console.Write("Cedula a buscar ");
            string? entrada = Console.ReadLine();

            if (int.TryParse(entrada, out int cedulaBuscada))
            {
                // Los datos se encuentran en disco fuera de la memoria RAM
                // Se lee el flujo del archivo linea por linea de manera secuencial StreamReader
                // Esto previene que se consuma memoria RAM excesiva al no cargar el archivo completo de golpe
                bool encontrado = false;
                int lineaActual = 0;

                using (StreamReader sr = new StreamReader(archivoCedulas))
                {
                    string? linea;
                    while ((linea = sr.ReadLine()) != null)
                    {
                        lineaActual++;
                        if (int.TryParse(linea, out int cedulaLeida))
                        {
                            if (cedulaLeida == cedulaBuscada)
                            {
                                encontrado = true; // Cedula encontrada en el archivo
                                break;
                            }
                        }
                    }
                }

                if (encontrado)
                {
                    Console.WriteLine($"Registrado Fila {lineaActual}");
                }
                else
                {
                    Console.WriteLine("No registrado");
                }
            }
            else
            {
                Console.WriteLine("Cedula invalida");
            }

            Console.WriteLine("\nPresione una tecla");
            Console.ReadKey();
        }

        #endregion
    }
}
