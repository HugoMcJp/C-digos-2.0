namespace proyecto7_musica
{
    // Clase que representa cada pista o canción dentro del reproductor
    public class cancion
    {
        // Propiedades para almacenar el título de la canción y el nombre del artista
        public string nombre { get; set; }
        public string artista { get; set; }

        // Constructor: inicializa la canción con su nombre y artista
        public cancion(string nombre, string artista)
        {
            // Se agregó 'this.' porque sin él 'nombre = nombre' no guardaba ningún dato
            this.nombre = nombre;
            this.artista = artista;
        }

        // Personaliza cómo se muestra la canción al imprimirla en consola
        public override string ToString()
        {
            return $"Nombre: {nombre} - {artista}";
        }
    }
}
C#
using System; // Necesario para usar Console.WriteLine

namespace proyecto7_musica
{
    // Clase que implementa una Lista Circular Simple:
    // El último nodo apunta de regreso al primero, permitiendo repetir la playlist en bucle infinito
    public class listacircular
    {
        // Puntero que señala la canción que está sonando o seleccionada actualmente
        private nodo actual;

        // Clase interna que representa cada nodo (eslabón) de la playlist
        private class nodo
        {
            public cancion datos;    // Información de la canción
            public nodo siguiente;   // Apunta a la siguiente canción de la lista

            public nodo(cancion cancion)
            {
                this.datos = cancion;
            }
        }

        // Agrega una nueva canción al final del círculo (justo antes de 'actual')
        public void agregar(cancion cancion)
        {
            nodo nuevo = new nodo(cancion);

            // CASO 1: Si la playlist está vacía, la canción se apunta a sí misma formando un círculo de 1
            if (actual == null)
            {
                actual = nuevo;
                nuevo.siguiente = nuevo;
                return;
            }

            // CASO 2: Si ya hay canciones, recorre el círculo hasta encontrar la última
            // (aquella cuyo 'siguiente' apunta de regreso a 'actual')
            nodo auxiliar = actual;

            while (auxiliar.siguiente != actual)
                auxiliar = auxiliar.siguiente;

            // Inserta la nueva canción al final y cierra el círculo apuntando a 'actual'
            auxiliar.siguiente = nuevo;
            nuevo.siguiente = actual;
        }

        // Avanza a la siguiente canción en el círculo y muestra cuál está sonando
        public void siguiente()
        {
            if (actual != null)
            {
                actual = actual.siguiente;
                Console.WriteLine($"Reproduciendo: {actual.datos}"); // Mayúsculas en Console.WriteLine
            }
            else
            {
                Console.WriteLine("La playlist está vacía.");
            }
        }

        // Recorre toda la lista circular una vez completa para mostrar todas las canciones
        public void mostrar()
        {
            if (actual == null)
            {
                Console.WriteLine("No hay canciones en la playlist.");
                return;
            }

            nodo auxiliar = actual; // Empieza desde la canción actual

            // Se usa 'do-while' porque al inicio 'auxiliar == actual'; avanza hasta dar la vuelta completa
            do
            {
                Console.WriteLine(auxiliar.datos);
                auxiliar = auxiliar.siguiente;

            } while (auxiliar != actual);
        }
    }
}
using System; // Necesario para usar Console

namespace proyecto7_musica
{
    internal class Program
    {
        // Instancia de la lista circular que almacena las canciones
        static listacircular playlist = new listacircular();

        // Se quitaron el punto y coma ';' tras Main() y se abrieron sus llaves '{ }' correctamente
        static void Main()
        {
            // Se declaró la variable 'opcion' que faltaba en el código original
            int opcion;

            // Se agregó el ciclo 'do-while' para que el menú se repita hasta que el usuario elija 0 (Salir)
            do
            {
                Console.Clear();
                Console.WriteLine("=== REPRODUCTOR ===");
                Console.WriteLine("1. Agregar canción");
                Console.WriteLine("2. Siguiente");
                Console.WriteLine("3. Mostrar playlist");
                Console.WriteLine("0. Salir");
                Console.Write("Opción: ");

                opcion = int.Parse(Console.ReadLine());

                // Ejecuta la acción correspondiente según la opción seleccionada
                switch (opcion)
                {
                    case 1:
                        Console.Write("Canción: ");
                        string nombre = Console.ReadLine();

                        Console.Write("Artista: ");
                        string artista = Console.ReadLine();

                        // Crea la canción y la inserta en la lista circular
                        playlist.agregar(new cancion(nombre, artista));
                        Console.WriteLine("Canción agregada.");
                        Console.ReadKey();
                        break;

                    case 2:
                        // Avanza a la siguiente canción en bucle
                        playlist.siguiente();
                        Console.ReadKey();
                        break;

                    case 3:
                        // Muestra todas las canciones guardadas en la playlist
                        playlist.mostrar();
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 0);
        }
    }
}


 
     


     






             




                


