using System;
using System.Collections.Generic;
using System.Linq;
using Core; // Importa el namespace Core para acceder a Autor y Libro

namespace Application
{
    public class Program
    {
        // Lista para almacenar todos los libros en la biblioteca
        private static List<Libro> biblioteca = new List<Libro>();

        public static void Main(string[] args)
        {
            CargarDatosEjemplo(); // Cargar datos de ejemplo al iniciar la aplicación
            MostrarMenu();       // Mostrar el menú interactivo
        }

        // Carga datos de ejemplo de autores y libros en la biblioteca
        private static void CargarDatosEjemplo()
        {
            // Autores de ejemplo
            Autor autor1 = new Autor("Isaac Asimov", "Rusia", 1920);
            Autor autor2 = new Autor("Octavio Paz", "México", 1914);
            Autor autor3 = new Autor("Ray Bradbury", "Estados Unidos", 1920);
            Autor autor4 = new Autor("Ursula K. Le Guin", "Estados Unidos", 1929);

            // Libros de ejemplo
            biblioteca.Add(new Libro(
                "Fundación",
                "978-0-553-80371-7",
                "Ciencia Ficción",
                1951,
                "Doubleday",
                new List<Autor> { autor1 }
            ));

            biblioteca.Add(new Libro(
                "Yo, Robot",
                "978-0-553-38256-3",
                "Ciencia Ficción",
                1950,
                "Gnome Press",
                new List<Autor> { autor1 }
            ));

            biblioteca.Add(new Libro(
                "El laberinto de la soledad",
                "978-968-16-0371-1",
                "Ensayo",
                1950,
                "Fondo de Cultura Económica",
                new List<Autor> { autor2 }
            ));

            biblioteca.Add(new Libro(
                "Crónicas Marcianas",
                "978-0-307-47477-1",
                "Ciencia Ficción",
                1950,
                "Doubleday",
                new List<Autor> { autor3 }
            ));

            biblioteca.Add(new Libro(
                "Un mago de Terramar",
                "978-0-547-73926-2",
                "Fantasía",
                1968,
                "Parnassus Press",
                new List<Autor> { autor4 }
            ));

            biblioteca.Add(new Libro(
                "Cien años de soledad",
                "978-0-307-47477-1",
                "Realismo Mágico",
                1967,
                "Editorial Sudamericana",
                new List<Autor> { new Autor("Gabriel García Márquez", "Colombia", 1927) }
            ));
        }

        // Muestra el menú interactivo al usuario
        private static void MostrarMenu()
        {
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("--- Gestión de Biblioteca ---");
                Console.WriteLine("1. Mostrar todos los libros");
                Console.WriteLine("2. Obtener libros de Ciencia Ficción");
                Console.WriteLine("3. Obtener libros de Octavio Paz");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");

                string? opcion = Console.ReadLine(); // Lee la entrada del usuario

                switch (opcion)
                {
                    case "1":
                        MostrarTodosLosLibros(biblioteca);
                        break;
                    case "2":
                        List<Libro> librosCienciaFiccion = ObtenerLibrosCienciaFiccion();
                        MostrarTodosLosLibros(librosCienciaFiccion);
                        break;
                    case "3":
                        List<Libro> librosOctavioPaz = ObtenerLibrosDeOctavioPaz();
                        MostrarTodosLosLibros(librosOctavioPaz);
                        break;
                    case "4":
                        salir = true;
                        Console.WriteLine("Saliendo de la aplicación. ¡Hasta luego!");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }
            }
        }

        // Muestra una lista de libros (generalmente los resultados de un filtro)
        private static void MostrarTodosLosLibros(List<Libro> librosAMostrar)
        {
            if (librosAMostrar != null && librosAMostrar.Any())
            {
                Console.WriteLine("--- Libros Encontrados ---");
                foreach (var libro in librosAMostrar)
                {
                    libro.MostrarInfo();
                }
            }
            else
            {
                Console.WriteLine("No se encontraron libros con ese criterio.");
            }
        }

        // Caso de uso: Obtener todos los libros de ciencia ficción
        // Asume que "ciencia ficción" puede estar en 'Prensa' o 'Editorial'
        private static List<Libro> ObtenerLibrosCienciaFiccion()
        {
            // LINQ para filtrar libros
            return biblioteca.Where(libro =>
                libro.Prensa.Contains("ciencia ficción", StringComparison.OrdinalIgnoreCase) ||
                libro.Editorial.Contains("ciencia ficción", StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        // Caso de uso: Obtener todos los libros escritos por "Octavio Paz"
        private static List<Libro> ObtenerLibrosDeOctavioPaz()
        {
            // LINQ para filtrar libros que tengan a "Octavio Paz" entre sus autores
            return biblioteca.Where(libro =>
                libro.Autores.Any(autor =>
                    autor.Nombre.Equals("Octavio Paz", StringComparison.OrdinalIgnoreCase)
                )
            ).ToList();
        }
    }
}
