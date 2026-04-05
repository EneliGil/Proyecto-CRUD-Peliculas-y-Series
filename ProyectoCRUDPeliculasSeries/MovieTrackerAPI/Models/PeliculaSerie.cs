namespace MovieTrackerAPI.Models
{
    public class PeliculaSerie
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Genero { get; set; }
        public string Tipo { get; set; } // Película o Serie
        public string Estado { get; set; } // Pendiente, Viendo, Vista
        public string Plataforma { get; set; } // Netflix, HBO, etc.
    }
}