namespace proyecto2_restaurante
{
    // Clase que representa a un grupo de clientes que llega al restaurante
    public class cliente
    {
        // Propiedades para guardar el nombre del cliente y cuántas personas vienen con él
        public string nombre { get; set; }
        public int Personas { get; set; }

        // Constructor: recibe los datos al registrar un cliente y los guarda en el objeto
        public cliente(string nombre, int cantidadPersonas)
        {
            // Se agregó 'this.' porque sin él 'nombre = nombre' no guardaba el dato
            this.nombre = nombre;
            // Se corrigió la asignación usando el parámetro 'cantidadPersonas'
            this.Personas = cantidadPersonas;
        }

        // Define cómo se mostrará el texto del cliente al imprimirlo en consola
        public override string ToString()
        {
            return $"{nombre} - {Personas} personas";
        }
    }
}









