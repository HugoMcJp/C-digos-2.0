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
using System;

namespace proyecto2_restaurante
{
    // Clase que implementa una Cola (FIFO: el primero en llegar es el primero en recibir mesa)
    public class cola
    {
        // Punteros al inicio (próximo en pasar) y al final (último que llegó) de la fila
        private Nodo frente;
        private Nodo final;

        // Clase interna 'Nodo' que faltaba definir para enlazar a los clientes en la fila
        private class Nodo
        {
            public cliente Cliente;   // Datos del cliente almacenado en este nodo
            public Nodo Siguiente;    // Referencia al siguiente cliente en la fila

            public Nodo(cliente cliente)
            {
                this.Cliente = cliente;
                this.Siguiente = null;
            }
        }

        // Agrega un nuevo cliente al final de la fila de espera
        public void encolar(cliente cliente)
        {
            Nodo nuevoNodo = new Nodo(cliente);

            // Si la fila está vacía, el nuevo cliente es tanto el primero como el último
            if (frente == null)
            {
                frente = nuevoNodo;
                final = nuevoNodo;
            }
            else
            {
                // Si ya hay gente esperando, lo conecta detrás del último y actualiza 'final'
                final.Siguiente = nuevoNodo;
                final = nuevoNodo;
            }
        }

        // Saca y devuelve al primer cliente de la fila para asignarle una mesa
        public cliente desencolar()
        {
            // Se cerró la llave del 'if' correctamente para que el resto del código sí se ejecute
            if (frente == null)
            {
                return null; // Si no hay nadie esperando, devuelve null
            }

            cliente cliente = frente.Cliente; // Guarda los datos del cliente que va a pasar
            frente = frente.Siguiente;        // Mueve el frente al siguiente cliente de la fila

            // Si la fila quedó vacía tras sacar al cliente, también limpia el puntero 'final'
            if (frente == null)
                final = null;

            return cliente;
        }

        // Muestra en pantalla a todos los clientes en la lista de espera en orden de llegada
        public void mostrar()
        {
            if (frente == null)
            {
                Console.WriteLine("No hay clientes en espera.");
                return;
            }

            Nodo actual = frente; // Empieza desde el primer cliente de la fila

            while (actual != null)
            {
                // Se corrigió 'actual.datos' por 'actual.Cliente' y mayúsculas en Console.WriteLine
                Console.WriteLine(actual.Cliente);
                actual = actual.Siguiente; // Avanza al siguiente cliente
            }
        }
    }
}
using System;

namespace proyecto2_restaurante
{
    internal class program
    {
        // Instancia de la cola que almacena la lista de espera del restaurante
        static cola espera = new cola();

        // Punto de entrada principal del programa (Main con 'M' mayúscula)
        static void Main()
        {
            int opcion;

            // Ciclo que mantiene activo el menú hasta que el usuario elija 0 (Salir)
            do
            {
                Console.Clear();
                Console.WriteLine("=== RESTAURANTE ===");
                Console.WriteLine("1. Agregar cliente");
                Console.WriteLine("2. Asignar mesa");
                Console.WriteLine("3. Mostrar espera");
                Console.WriteLine("0. Salir");
                Console.Write("Opción: ");

                opcion = int.Parse(Console.ReadLine());

                // Ejecuta la acción según la opción elegida
                switch (opcion)
                {
                    case 1:
                        agregar();
                        break;

                    case 2:
                        // Se quitó el espacio en el nombre del método ('asignar mesa' -> 'asignarmesa')
                        asignarmesa();
                        break;

                    case 3:
                        espera.mostrar();
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 0);
        }

        // Pide los datos de un cliente nuevo y lo forma al final de la cola
        static void agregar()
        {
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            // Se agregó el punto y coma ';' faltante al final de la línea
            Console.Write("Número de personas: ");
            int personas = int.Parse(Console.ReadLine());

            // Crea el cliente y lo mete a la cola de espera
            espera.encolar(new cliente(nombre, personas));

            Console.WriteLine("Cliente agregado.");
            Console.ReadKey();
        }

        // Atiende al primer cliente de la cola y le asigna una mesa
        static void asignarmesa()
        {
            cliente cliente = espera.desencolar();

            if (cliente == null)
                Console.WriteLine("No hay clientes.");
            else
                Console.WriteLine($"Mesa asignada a {cliente}");

            Console.ReadKey();
        }
    }
}









