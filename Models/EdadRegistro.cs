namespace MiAsistenteTareas.Models
{
    public class EdadRegistro
    {
        public int Id { get; set; }
        public int AñoNacimiento { get; set; }
        public int Edad { get; set; }
        public bool EsMayorDeEdad { get; set; }
        public DateTime FechaConsulta { get; set; }
    }
}
