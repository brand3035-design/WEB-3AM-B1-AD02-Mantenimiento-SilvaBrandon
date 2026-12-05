using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AutoControl360.Models.ViewModels
{
    // Datos del formulario de Crear / Editar + listas de los combobox
    public class MantenimientoFormViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Vehículo")]
        [Required(ErrorMessage = "Seleccione un vehículo.")]
        public int? IdVehiculo { get; set; }

        [Display(Name = "Tipo de mantenimiento")]
        [Required(ErrorMessage = "Seleccione el tipo de mantenimiento.")]
        public int? IdTipoMantenimiento { get; set; }

        [Display(Name = "Fecha")]
        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Fecha { get; set; }

        [Display(Name = "Hora")]
        [Required(ErrorMessage = "La hora es obligatoria.")]
        [DataType(DataType.Time)]
        [DisplayFormat(DataFormatString = @"{0:hh\:mm}", ApplyFormatInEditMode = true)]
        public TimeSpan? Hora { get; set; }

        [Display(Name = "Kilometraje")]
        [Required(ErrorMessage = "El kilometraje es obligatorio.")]
        [Range(0, 2000000, ErrorMessage = "El kilometraje debe estar entre 0 y 2.000.000 km.")]
        public int? Kilometraje { get; set; }

        [Display(Name = "Estado")]
        [Required(ErrorMessage = "Seleccione el estado.")]
        public string Estado { get; set; } = EstadosMantenimiento.Pendiente;

        [Display(Name = "Observaciones")]
        [StringLength(500, ErrorMessage = "Las observaciones no pueden superar los 500 caracteres.")]
        public string? Observaciones { get; set; }

        // Listas cargadas desde la base de datos (no se envían en el POST)
        public IEnumerable<SelectListItem> Vehiculos { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> TiposMantenimiento { get; set; } = new List<SelectListItem>();

        public bool EsEdicion => Id > 0;
    }
}
