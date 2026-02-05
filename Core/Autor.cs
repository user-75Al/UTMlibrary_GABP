using System;

namespace Core
{
    public class Autor
    {
        public string Nombre { get; set; }
        public string PaisOrigen { get; set; }
        public int AnioNacimiento { get; set; }

        public Autor(string nombre, string paisOrigen, int anioNacimiento)
        {
            Nombre = nombre;
            PaisOrigen = paisOrigen;
            AnioNacimiento = anioNacimiento;
        }

        public void MostrarInfo()
        {
            Console.WriteLine($"  Autor: {Nombre}");
            Console.WriteLine($"    País de Origen: {PaisOrigen}");
            Console.WriteLine($"    Año de Nacimiento: {AnioNacimiento}");
        }
    }
}
