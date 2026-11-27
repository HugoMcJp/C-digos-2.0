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
// Se unificó el namespace a 'proyecto1_clinica' en minúsculas para que coincida con las demás clases
namespace proyecto1_clinica
{
    // Se corrigió la llave de apertura '{' que estaba invertida después del namespace
    // Clase que representa cada eslabón (vagón) de la fila de pacientes
    public class nodo
    {
        public paciente datos;   // Guarda el objeto paciente
        public nodo siguiente;   // Apunta al siguiente paciente en la fila

        // Constructor: crea un nodo con los datos del paciente y sin enlace siguiente
        public nodo(paciente paciente)
        {
            this.datos = paciente;
            this.siguiente = null;
        }
    }
}
using System;

namespace proyecto1_clinica
{
    // Clase que administra la fila de pacientes en orden de llegada (FIFO)
    public class Cola
    {
        private nodo frente; // Puntero al primer paciente de la fila (próximo en pasar)
        private nodo final;  // Puntero al último paciente que llegó a la fila

        // Constructor: inicializa la cola vacía
        public Cola()
        {
            frente = null;
            final = null;
        }

        // Agrega un nuevo paciente al final de la fila
        public void encolar(paciente paciente)
        {
            nodo nuevoNodo = new nodo(paciente);

            // Si la fila está vacía, el nuevo paciente es tanto el primero como el último
            if (frente == null)
            {
                frente = nuevoNodo;
                final = nuevoNodo;
            }
            else
            {
                // Si ya hay pacientes esperando, lo conecta detrás del último y actualiza 'final'
                final.siguiente = nuevoNodo;
                final = nuevoNodo;
            }
        }

        // Saca y devuelve al primer paciente de la fila para pasarlo a consulta
        public paciente desencolar()
        {
            if (frente == null)
                return null; // Si no hay nadie esperando, devuelve null

            paciente paciente = frente.datos; // Guarda los datos del paciente que va a pasar
            frente = frente.siguiente;        // Mueve el frente al siguiente paciente de la fila

            // Si la fila quedó vacía tras sacar al paciente, también limpia 'final'
            if (frente == null)
                final = null;

            return paciente;
        }

        // Imprime en consola toda la lista de pacientes en espera
        public void mostrar()
        {
            if (frente == null)
            {
                Console.WriteLine("No hay pacientes registrados.");
                return;
            }

            nodo aux = frente; // Empieza desde el primer paciente de la fila

            while (aux != null)
            {
                Console.WriteLine(aux.datos); // Usa ToString() de paciente automáticamente
                aux = aux.siguiente;          // Avanza al siguiente nodo
            }
        }
    }
}
using System; // Mayúscula en System

namespace proyecto1_clinica
{
    internal class Program
    {
        // Instancia de la cola donde se almacenan los pacientes en espera
        static Cola pacientes = new Cola();

        // Punto de entrada principal del programa
        static void Main(string[] args)
        {
            int opcion;

            // Mantiene el menú activo hasta que el usuario elija 0 (Salir)
            do
            {
                Console.Clear();

                Console.WriteLine("===== CLINICA =====");
                Console.WriteLine("1. Registrar paciente");
                Console.WriteLine("2. Atender pacientes");
                Console.WriteLine("3. Mostrar pacientes");
                Console.WriteLine("0. Salir");
                Console.Write("Opción: ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        // Se corrigió la llamada para que coincida con el nombre real del método 'registrar()'
                        registrar();
                        break;
                    case 2:
                        // Se corrigió la llamada para que coincida con el nombre real del método 'atender()'
                        atender();
                        break;
                    case 3:
                        pacientes.mostrar();
                        Console.ReadKey(); // Mayúsculas en Console.ReadKey
                        break;
                }

            } while (opcion != 0);
        }

        // Pide los datos del paciente por consola y lo agrega al final de la cola
        static void registrar()
        {
            Console.Write("Expediente: ");
            int expediente = int.Parse(Console.ReadLine());

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Edad: ");
            int edad = int.Parse(Console.ReadLine());

            Console.Write("Prioridad: ");
            int prioridad = int.Parse(Console.ReadLine());

            // Crea el objeto paciente con los datos capturados
            paciente paciente = new paciente(expediente, nombre, edad, prioridad);

            // Mete al paciente en la cola de espera
            pacientes.encolar(paciente);

            Console.WriteLine("Paciente registrado.");
            Console.ReadKey();
        }

        // Saca al primer paciente de la cola para atenderlo y muestra sus datos
        static void atender()
        {
            paciente paciente = pacientes.desencolar();

            // Se corrigió la condición invertida: estaba '!= null' cuando debía ser '== null'
            if (paciente == null)
                Console.WriteLine("No hay pacientes.");
            else
            {
                Console.WriteLine("Atendiendo:");
                Console.WriteLine(paciente);
            }

            Console.ReadKey();
        }
    }
}


                    




