namespace Core
{
    public class Autor
    {
        public string Nombre { get; set; }
        public string PaisOrigen { get; set; }
        public int AñoNacimiento { get; set; }

        // Constructor con parámetros
        public Autor(string nombre, string paisOrigen, int añoNacimiento)
        {
            Nombre = nombre;
            PaisOrigen = paisOrigen;
            AñoNacimiento = añoNacimiento;
        }

        // Método para mostrar información del autor
        public void MostrarInfo()
        {
            Console.WriteLine($"- Autor: {Nombre}, Origen: {PaisOrigen}, Nacido: {AñoNacimiento}");
        }
    }
}
