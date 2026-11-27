namespace proyecto1_clinica
{
    // Clase que representa a un paciente que llega a la clínica
    public class paciente
    {
        // Propiedades para almacenar los datos médicos y personales del paciente
        public int expediente { get; set; }
        public string nombre { get; set; }
        public int edad { get; set; }
        public int prioridad { get; set; }

        // Constructor: recibe los datos al registrar un paciente y los guarda en el objeto
        public paciente(int expediente, string nombre, int edad, int prioridad)
        {
            // Se agregó 'this.' porque sin él 'expediente = expediente' no guardaba ningún valor
            this.expediente = expediente;
            this.nombre = nombre;
            this.edad = edad;
            this.prioridad = prioridad;
        }

        // Personaliza el formato en que se imprimen los datos del paciente en consola
        public override string ToString()
        {
            return $"Expediente: {expediente} | " +
                   $"Nombre: {nombre} | " +
                   $"Edad: {edad} | " +
                   $"Prioridad: {prioridad}";
        }
    }
}


                    




