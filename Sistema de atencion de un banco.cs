using System;

namespace proyecto8_Banco
{
    // Clase que representa a cada persona que llega al banco
    public class cliente
    {
        // Propiedades para almacenar los datos del cliente
        public int turno { get; set; }
        public string nombre { get; set; }
        public int prioridad { get; set; }

        // Constructor: recibe los datos al crear un cliente nuevo y los asigna a sus propiedades
        public cliente(int turno, string nombre, int prioridad)
        {
            this.turno = turno;
            this.nombre = nombre;
            this.prioridad = prioridad;
        }

        // Sobrescribe el método ToString para definir cómo se mostrará el cliente al imprimirlo en consola
        public override string ToString()
        {
            return $"Turno: {turno}, Nombre: {nombre}, Prioridad: {prioridad}";
        }
    }

    // Clase que administra la fila mediante una lista enlazada ordenada por prioridad
    public class colaprioridad
    {
        // Puntero que siempre señala al primer cliente de la fila (el próximo en ser atendido)
        private nodo frente;

        // Clase interna que representa cada eslabón (vagón) de la lista enlazada
        private class nodo
        {
            public cliente datos;    // Información del cliente guardado en este nodo
            public nodo siguiente;   // Referencia (puntero) al siguiente nodo en la fila

            public nodo(cliente datos)
            {
                this.datos = datos;
                this.siguiente = null; // Al crearse, aún no apunta a nadie detrás de él
            }
        }

        // Método para agregar un cliente en la posición que le corresponde según su prioridad
        // Nota: Un número menor indica mayor prioridad (ej. Prioridad 1 pasa antes que Prioridad 2)
        public void insertar(cliente cliente)
        {
            // Se envuelve al cliente dentro de un nuevo nodo
            nodo nuevo = new nodo(cliente);

            // CASO 1: La fila está vacía O el nuevo cliente tiene mayor prioridad que el primero
            if (frente == null || cliente.prioridad < frente.datos.prioridad)
            {
                nuevo.siguiente = frente; // El nuevo nodo apunta al que antes era el primero
                frente = nuevo;           // El nuevo nodo se convierte en el inicio de la fila
                return;                   // Termina el método
            }

            // CASO 2: El cliente debe ir en medio o al final de la fila
            nodo actual = frente; // Puntero auxiliar para recorrer la fila desde el inicio

            // Avanza mientras haya alguien detrás Y ese alguien tenga mayor o igual prioridad (<=)
            // Usar '<=' garantiza que, ante igual prioridad, se respete el orden de llegada (FIFO)
            while (actual.siguiente != null && actual.siguiente.datos.prioridad <= cliente.prioridad)
            {
                actual = actual.siguiente;
            }

            // Enlaza el nuevo nodo en el hueco encontrado sin perder el resto de la fila
            nuevo.siguiente = actual.siguiente; // El nuevo apunta al que seguía después de 'actual'
            actual.siguiente = nuevo;           // 'actual' ahora apunta al nuevo nodo
        }

        // Método para sacar y devolver al cliente que está hasta adelante de la fila
        public cliente atender()
        {
            // Si no hay nadie en la fila, devuelve null
            if (frente == null)
                return null;

            cliente clienteAtendido = frente.datos; // Guarda los datos del cliente que va a pasar
            frente = frente.siguiente;              // Mueve el frente al segundo cliente de la fila

            return clienteAtendido;                 // Devuelve el cliente atendido
        }

        // Método para imprimir en pantalla toda la fila en orden de atención
        public void mostrar()
        {
            if (frente == null)
            {
                Console.WriteLine("La cola está vacía.");
                return;
            }

            nodo actual = frente; // Empieza desde el frente

            // Recorre nodo por nodo hasta llegar al final (null)
            while (actual != null)
            {
                Console.WriteLine(actual.datos); // Usa automáticamente el ToString() de cliente
                actual = actual.siguiente;       // Avanza al siguiente nodo
            }
        }
    }
}








