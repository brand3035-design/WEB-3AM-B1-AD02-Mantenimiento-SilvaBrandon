namespace AutoControl360.Models
{
    // Representa un registro de la tabla TiposMantenimiento (catálogo)
    public class TipoMantenimiento
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
    }
}
