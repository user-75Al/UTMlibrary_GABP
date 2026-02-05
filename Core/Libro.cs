using System;
using System.Collections.Generic;
using System.Linq;

namespace Core
{
    public class Libro
    {
        public string Nombre { get; set; }
        public string ISBN { get; set; }
        public string Prensa { get; set; } // Categoría, como "Ciencia Ficción"
        public int AnioPublicacion { get; set; }
        public string Editorial { get; set; }
        public List<Autor> Autores { get; set; }

        public Libro(string nombre, string isbn, string prensa, int anioPublicacion, string editorial, List<Autor> autores)
        {
            Nombre = nombre;
            ISBN = isbn;
            Prensa = prensa;
            AnioPublicacion = anioPublicacion;
            Editorial = editorial;
            Autores = autores;
        }

        public void MostrarInfo()
        {
            Console.WriteLine($"----------------------------------------");
            Console.WriteLine($"Título: {Nombre}");
            Console.WriteLine($"  ISBN: {ISBN}");
            Console.WriteLine($"  Prensa: {Prensa}");
            Console.WriteLine($"  Año de Publicación: {AnioPublicacion}");
            Console.WriteLine($"  Editorial: {Editorial}");
            Console.WriteLine("  Autores:");
            if (Autores != null && Autores.Any())
            {
                foreach (var autor in Autores)
                {
                    Console.WriteLine($"    - {autor.Nombre} ({autor.PaisOrigen}, {autor.AnioNacimiento})");
                }
            }
            else
            {
                Console.WriteLine("    No se especificaron autores.");
            }
            Console.WriteLine($"----------------------------------------");
        }
    }
}
