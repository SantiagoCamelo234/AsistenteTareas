namespace MiAsistenteTareas.Models
{
    public class JuegoAdivinar
    {
        public int Id { get; set; }
        public int NumeroSecreto { get; set; } = 7; // fijo según enunciado
        public int Intentos { get; set; }
        public bool Ganado { get; set; }
        public DateTime Fecha { get; set; }
    }
}
