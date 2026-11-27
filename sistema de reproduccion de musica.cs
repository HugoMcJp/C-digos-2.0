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
    


 
     


     






             




                


