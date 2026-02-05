using System;
using System.Collections.Generic;
using System.Linq;

namespace Core
{
    public class Libro
    {
        public string Nombre { get; set; }
        public string ISBN { get; set; }
        public string Prensa { get; set; } // Puede ser "ciencia ficción" u otros géneros/categorías
        public int AñoPublicacion { get; set; }
        public string Editorial { get; set; }
        public List<Autor> Autores { get; set; } // Relación muchos a muchos con Autor

        // Constructor con parámetros, incluyendo la lista de autores
        public Libro(string nombre, string isbn, string prensa, int añoPublicacion, string editorial, List<Autor> autores)
        {
            Nombre = nombre;
            ISBN = isbn;
            Prensa = prensa;
            AñoPublicacion = añoPublicacion;
            Editorial = editorial;
            Autores = autores ?? new List<Autor>(); // Inicializar la lista si es nula
        }

        // Método para mostrar información del libro y sus autores
        public void MostrarInfo()
        {
            Console.WriteLine($"\n--- Información del Libro ---");
            Console.WriteLine($"Título: {Nombre}");
            Console.WriteLine($"ISBN: {ISBN}");
            Console.WriteLine($"Prensa/Género: {Prensa}");
            Console.WriteLine($"Año de Publicación: {AñoPublicacion}");
            Console.WriteLine($"Editorial: {Editorial}");
            Console.WriteLine($"Autores:");
            if (Autores != null && Autores.Any())
            {
                foreach (var autor in Autores)
                {
                    autor.MostrarInfo(); // Reutiliza el método MostrarInfo de Autor
                }
            }
            else
            {
                Console.WriteLine("- Ningún autor registrado.");
            }
            Console.WriteLine("-----------------------------");
        }
    }
}
