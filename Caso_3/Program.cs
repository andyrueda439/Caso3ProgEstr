using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso_3
{
    internal class Software
    {
        // Atributos del software
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Version { get; set; }

        // Constructor: sirve para crear un nuevo software con sus datos
        public Software(int id, string nombre, string version)
        {
            Id = id;
            Nombre = nombre;
            Version = version;
        }

        // Muestra el software en formato texto cuando se imprime
        public override string ToString()
        {
            return $"ID: {Id} | Nombre: {Nombre} | Versión: {Version}";
        }
        static void Main(string[] args)
        {
            // Lista donde se guardarán los programas registrados
            List<Software> catalogo = new List<Software>();
            int opcion;

            do
            {
                Console.WriteLine("\nCatálogo de Software Universitario");
                Console.WriteLine("1. Agregar programa");
                Console.WriteLine("2. Eliminar programa");
                Console.WriteLine("3. Buscar programa por nombre");
                Console.WriteLine("4. Mostrar catálogo completo");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                
                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese ID: ");
                        int id = int.Parse(Console.ReadLine());
                        Console.Write("Ingrese nombre del software: ");
                        string nombre = Console.ReadLine();
                        Console.Write("Ingrese versión: ");
                        string version = Console.ReadLine();

                        // Se crea y se agrega a la lista
                        catalogo.Add(new Software(id, nombre, version));
                        Console.WriteLine("Programa agregado correctamente.");
                        break;

                    case 2:
                        Console.Write("Ingrese el nombre del software a eliminar: ");
                        string nombreEliminar = Console.ReadLine();

                        Software eliminar = catalogo.Find(s => s.Nombre.Equals(nombreEliminar, StringComparison.OrdinalIgnoreCase));

                        if (eliminar != null)
                        {
                            catalogo.Remove(eliminar);
                            Console.WriteLine("Programa eliminado.");
                        }
                        else
                        {
                            Console.WriteLine("No se encontró el programa.");
                        }
                        break;

                    case 3:
                        Console.Write("Ingrese nombre del software a buscar: ");
                        string nombreBuscar = Console.ReadLine();

                        Software encontrado = catalogo.Find(s => s.Nombre.Equals(nombreBuscar, StringComparison.OrdinalIgnoreCase));

                        if (encontrado != null)
                        {
                            Console.WriteLine("Programa encontrado:");
                            Console.WriteLine(encontrado);
                        }
                        else
                        {
                            Console.WriteLine("No se encontró el programa.");
                        }
                        break;

                    case 4:
                        Console.WriteLine("\nCatálogo actual:");
                        if (catalogo.Count == 0)
                        {
                            Console.WriteLine("El catálogo está vacío.");
                        }
                        else
                        {
                            foreach (Software s in catalogo)
                            {
                                Console.WriteLine(s);
                            }
                        }
                        break;

                    case 5:
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Intente nuevamente.");
                        break;
                }

            } while (opcion != 5); // Se repite mientras no elija salir
        
        }
    }
}
