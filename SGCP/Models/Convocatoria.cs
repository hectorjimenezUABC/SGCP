namespace SGCP.Models
{
    public class Convocatoria
    {
        public int Id { get; set; }
        public required string Titulo { get; set; }
        public required string Descripcion { get; set; }
        public int IdPeriodo { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public bool Activa { get; set; } = true;
        public string? Color { get; set; } = "#00753E"; // Color por defecto verde
        
        // Navegación
        public Periodo? Periodo { get; set; }
    }
}
