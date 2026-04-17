using System.ComponentModel.DataAnnotations;

namespace Autos.Web.Models;

public class AutoViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La marca es obligatoria.")]
    [StringLength(100)]
    [Display(Name = "Marca")]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "El modelo es obligatorio.")]
    [StringLength(100)]
    [Display(Name = "Modelo")]
    public string Modelo { get; set; } = string.Empty;

    [Range(1900, 2100, ErrorMessage = "Ingrese un año válido.")]
    [Display(Name = "Año")]
    public int Anio { get; set; }

    [Required(ErrorMessage = "El tipo de auto es obligatorio.")]
    [StringLength(50)]
    [Display(Name = "Tipo de auto")]
    public string TipoAuto { get; set; } = string.Empty;

    [Range(1, 100, ErrorMessage = "La cantidad de asientos debe ser mayor a 0.")]
    [Display(Name = "Cantidad de asientos")]
    public int CantidadAsientos { get; set; }

    [Required(ErrorMessage = "El color es obligatorio.")]
    [StringLength(50)]
    [Display(Name = "Color")]
    public string Color { get; set; } = string.Empty;

    [Range(1, 10, ErrorMessage = "El número de puertas debe ser mayor a 0.")]
    [Display(Name = "Número de puertas")]
    public int NumeroPuertas { get; set; }

    [Required(ErrorMessage = "La transmisión es obligatoria.")]
    [StringLength(30)]
    [Display(Name = "Transmisión")]
    public string Transmision { get; set; } = string.Empty;

    [Display(Name = "Fecha de creación")]
    public DateTime FechaCreacion { get; set; }

    [Display(Name = "Fecha de actualización")]
    public DateTime? FechaActualizacion { get; set; }
}
