namespace AutoControl360.Models
{
    // Representa un registro de la tabla Vehiculos
    public class Vehiculo
    {
        public int Id { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int Anio { get; set; }
        public int Kilometraje { get; set; }

        // Texto que se muestra en el combobox: "PBA-1234 - Chevrolet Aveo Family"
        public string Descripcion => $"{Placa} - {Marca} {Modelo}";
    }
}
