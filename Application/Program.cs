using System;
using System.Collections.Generic;
using System.Linq;
using Core; // Importa el namespace Core donde están las clases Autor y Libro

namespace Application
{
    public class Program
    {
        private static List<Libro> libros = new();
        private static List<Autor> autores = new();

        public static void Main(string[] args)
        {
            InicializarDatos();
            MostrarMenu();
        }

        private static void InicializarDatos()
        {
            // --- Autores ---
            var autorOctavioPaz = new Autor("Octavio Paz", "México", 1914);
            var autorFrankHerbert = new Autor("Frank Herbert", "Estados Unidos", 1920);
            var autorIsaacAsimov = new Autor("Isaac Asimov", "Rusia", 1920); // Aunque vivió la mayor parte en EE.UU.
            var autorGeorgeOrwell = new Autor("George Orwell", "India Británica", 1903);
            var autorGabrielGarciaMarquez = new Autor("Gabriel García Márquez", "Colombia", 1927);
            var autorJKRowling = new Autor("J.K. Rowling", "Reino Unido", 1965);

            autores.Add(autorOctavioPaz);
            autores.Add(autorFrankHerbert);
            autores.Add(autorIsaacAsimov);
            autores.Add(autorGeorgeOrwell);
            autores.Add(autorGabrielGarciaMarquez);
            autores.Add(autorJKRowling);


            // --- Libros ---
            libros.Add(new Libro(
                "El Laberinto de la Soledad",
                "978-9681603507",
                "Ensayo",
                1950,
                "Fondo de Cultura Económica",
                new List<Autor> { autorOctavioPaz }
            ));

            libros.Add(new Libro(
                "Piedra de Sol",
                "978-9682300067",
                "Poesía",
                1957,
                "Era",
                new List<Autor> { autorOctavioPaz }
            ));

            libros.Add(new Libro(
                "Cien años de soledad",
                "978-0307474728",
                "Realismo Mágico",
                1967,
                "Editorial Sudamericana",
                new List<Autor> { autorGabrielGarciaMarquez }
            ));

            libros.Add(new Libro(
                "Dune",
                "978-0441172719",
                "Ciencia Ficción",
                1965,
                "Chilton Books",
                new List<Autor> { autorFrankHerbert }
            ));

            libros.Add(new Libro(
                "Fundación",
                "978-0553803712",
                "Ciencia Ficción",
                1951,
                "Gnome Press",
                new List<Autor> { autorIsaacAsimov }
            ));

            libros.Add(new Libro(
                "1984",
                "978-0451524935",
                "Ciencia Ficción",
                1949,
                "Secker & Warburg",
                new List<Autor> { autorGeorgeOrwell }
            ));

            libros.Add(new Libro(
                "Harry Potter y la Piedra Filosofal",
                "978-0747532743",
                "Fantasía",
                1997,
                "Bloomsbury Publishing",
                new List<Autor> { autorJKRowling }
            ));

             libros.Add(new Libro(
                "El Aleph",
                "978-8420471850",
                "Ficción",
                1949,
                "Losada",
                new List<Autor> { new Autor("Jorge Luis Borges", "Argentina", 1899) } // Nuevo autor para este libro
            ));
        }

        private static void MostrarMenu()
        {
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n--- MENÚ DE GESTIÓN DE BIBLIOTECA ---");
                Console.WriteLine("1. Mostrar todos los libros");
                Console.WriteLine("2. Mostrar todos los autores");
                Console.WriteLine("3. Obtener todos los libros de Ciencia Ficción");
                Console.WriteLine("4. Obtener todos los libros escritos por \"Octavio Paz\"");
                Console.WriteLine("5. Salir del programa");
                Console.Write("Seleccione una opción: ");

                string? input = Console.ReadLine();
                if (int.TryParse(input, out int opcion))
                {
                    switch (opcion)
                    {
                        case 1:
                            MostrarTodosLibros();
                            break;
                        case 2:
                            MostrarTodosAutores();
                            break;
                        case 3:
                            ObtenerLibrosCienciaFiccion();
                            break;
                        case 4:
                            ObtenerLibrosPorAutor("Octavio Paz");
                            break;
                        case 5:
                            salir = true;
                            Console.WriteLine("Saliendo del programa. ¡Hasta luego!");
                            break;
                        default:
                            Console.WriteLine("Opción no válida. Por favor, intente de nuevo.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Entrada no válida. Por favor, ingrese un número.");
                }
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }

        private static void MostrarTodosLibros()
        {
            Console.WriteLine("\n--- TODOS LOS LIBROS ---");
            if (libros.Any())
            {
                foreach (var libro in libros)
                {
                    libro.MostrarInfo();
                }
            }
            else
            {
                Console.WriteLine("No hay libros registrados.");
            }
        }

        private static void MostrarTodosAutores()
        {
            Console.WriteLine("\n--- TODOS LOS AUTORES ---");
            if (autores.Any())
            {
                foreach (var autor in autores)
                {
                    autor.MostrarInfo();
                }
            }
            else
            {
                Console.WriteLine("No hay autores registrados.");
            }
        }

        private static void ObtenerLibrosCienciaFiccion()
        {
            Console.WriteLine("\n--- LIBROS DE CIENCIA FICCIÓN ---");
            // Usando LINQ para filtrar
            var librosCienciaFiccion = libros.Where(l => l.Prensa.Equals("Ciencia Ficción", StringComparison.OrdinalIgnoreCase)).ToList();

            if (librosCienciaFiccion.Any())
            {
                foreach (var libro in librosCienciaFiccion)
                {
                    libro.MostrarInfo();
                }
            }
            else
            {
                Console.WriteLine("No se encontraron libros de Ciencia Ficción.");
            }
        }

        private static void ObtenerLibrosPorAutor(string nombreAutor)
        {
            Console.WriteLine($"\n--- LIBROS ESCRITOS POR {nombreAutor.ToUpper()} ---");
            // Usando LINQ para filtrar libros por un autor específico
            var librosDelAutor = libros
                                .Where(l => l.Autores != null && l.Autores.Any(a => a.Nombre.Equals(nombreAutor, StringComparison.OrdinalIgnoreCase)))
                                .ToList();

            if (librosDelAutor.Any())
            {
                foreach (var libro in librosDelAutor)
                {
                    libro.MostrarInfo();
                }
            }
            else
            {
                Console.WriteLine($"No se encontraron libros escritos por {nombreAutor}.");
            }
        }
    }
}
