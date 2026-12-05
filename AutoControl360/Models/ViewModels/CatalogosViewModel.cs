namespace AutoControl360.Models.ViewModels
{
    // Vehículos y tipos de mantenimiento registrados en la BD
    public class CatalogosViewModel
    {
        public List<Vehiculo> Vehiculos { get; set; } = new();
        public List<TipoMantenimiento> TiposMantenimiento { get; set; } = new();
    }
}
