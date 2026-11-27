namespace proyecto6_tareas
{
    // Clase que representa cada tarea dentro del gestor
    public class tarea
    {
        // Propiedades para almacenar el número identificador, qué hay que hacer y su estado
        public int id { get; set; }
        public string descripcion { get; set; }
        public string estado { get; set; }

        // Constructor: inicializa la tarea con su ID, descripción y estado inicial "pendiente"
        public tarea(int id, string descripcion)
        {
            // Se agregó 'this.' porque sin él 'id = id' y 'descripcion = descripcion' no guardaban los datos
            this.id = id;
            this.descripcion = descripcion;
            this.estado = "pendiente";
        }

        // Define cómo se muestra la tarea al imprimirla en consola
        public override string ToString()
        {
            return $"{id} - {descripcion} - {estado}";
        }
    }
}
using System; // Necesario para usar Console.WriteLine

namespace proyecto6_tareas
{
    // Clase que implementa una Lista Doblemente Enlazada:
    // Cada nodo conoce tanto al nodo que va después ('siguiente') como al que va antes ('anterior')
    public class listadoble
    {
        // Puntero que siempre señala la primera tarea de la lista
        private nodo inicio;

        // Clase interna que representa cada eslabón (nodo) de la lista doble
        private class nodo
        {
            public tarea datos;      // Información de la tarea guardada en este nodo
            public nodo anterior;    // Referencia al nodo previo en la lista
            public nodo siguiente;   // Referencia al siguiente nodo en la lista

            public nodo(tarea datos)
            {
                this.datos = datos;
            }
        }

        // Agrega una nueva tarea al final de la lista doble
        public void insertar(tarea tarea)
        {
            nodo nuevo = new nodo(tarea);

            // CASO 1: Si la lista está vacía, la nueva tarea se convierte en el inicio
            if (inicio == null)
            {
                inicio = nuevo;
                return;
            }

            // CASO 2: Si ya hay tareas, avanza hasta el último nodo de la lista
            nodo actual = inicio;

            while (actual.siguiente != null)
                actual = actual.siguiente;

            // Conecta el nuevo nodo en ambos sentidos (doble enlace)
            actual.siguiente = nuevo; // El último apunta hacia adelante al nuevo
            nuevo.anterior = actual;  // El nuevo apunta hacia atrás al que antes era el último
        }

        // Recorre la lista desde el inicio buscando una tarea por su número de ID
        public tarea buscar(int id)
        {
            nodo actual = inicio;

            while (actual != null)
            {
                // Si encuentra el ID buscado, devuelve el objeto tarea completo
                if (actual.datos.id == id)
                    return actual.datos;

                actual = actual.siguiente;
            }

            return null; // Devuelve null si no existe ninguna tarea con ese ID
        }

        // Imprime en consola todas las tareas registradas desde la primera hasta la última
        public void mostrar()
        {
            if (inicio == null)
            {
                Console.WriteLine("No hay tareas registradas.");
                return;
            }

            nodo actual = inicio;

            while (actual != null)
            {
                Console.WriteLine(actual.datos); // Usa ToString() de tarea automáticamente
                actual = actual.siguiente;       // Avanza al siguiente nodo
            }
        }
    }
}
 
