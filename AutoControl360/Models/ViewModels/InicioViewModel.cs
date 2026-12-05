namespace AutoControl360.Models.ViewModels
{
    // Resumen que se muestra en la página de inicio
    public class InicioViewModel
    {
        public int Total { get; set; }
        public int Pendientes { get; set; }
        public int EnProceso { get; set; }
        public int Finalizados { get; set; }
        public List<Mantenimiento> Proximos { get; set; } = new();
    }
}
