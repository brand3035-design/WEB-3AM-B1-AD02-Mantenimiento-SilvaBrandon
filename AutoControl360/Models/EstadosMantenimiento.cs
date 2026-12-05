namespace AutoControl360.Models
{
    // Estados permitidos para un mantenimiento.
    // Son los mismos valores del CHECK CK_Mantenimientos_Estado en SQL Server.
    public static class EstadosMantenimiento
    {
        public const string Pendiente = "Pendiente";
        public const string EnProceso = "En proceso";
        public const string Finalizado = "Finalizado";
        public const string Cancelado = "Cancelado";

        public static readonly List<string> Lista = new() { Pendiente, EnProceso, Finalizado, Cancelado };

        // Clase de Bootstrap para pintar el estado como etiqueta de color
        public static string ClaseBadge(string estado) => estado switch
        {
            Pendiente => "text-bg-warning",
            EnProceso => "text-bg-info",
            Finalizado => "text-bg-success",
            Cancelado => "text-bg-secondary",
            _ => "text-bg-light"
        };
    }
}
