using Lock_In.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Lock_In.Core.Entities
{
    public class Mantenimientos
    {
        [Key]
        public int MantenimientoId { get; set; }

        [Required]
        public int CasilleroId { get; set; }

        [ForeignKey(nameof(CasilleroId))]
        public Casilleros? Casillero { get; set; }

        public int? InspeccionId { get; set; }

        [ForeignKey(nameof(InspeccionId))]
        public Inspecciones? Inspeccion { get; set; }

        [Required]
        public string UsuarioId { get; set; } = string.Empty;

        [ForeignKey(nameof(UsuarioId))]
        public ApplicationUser? UsuarioResponsable { get; set; }

        [Required]
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

        public DateTime? FechaInicio { get; set; }

        public DateTime? FechaFinalizacion { get; set; }

        [Required]
        [MaxLength(300)]
        public string Motivo { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? DescripcionTrabajo { get; set; }

        [Required]
        public EstadoMantenimiento Estado { get; set; } = EstadoMantenimiento.Pendiente;

        public bool? ReparacionExitosa { get; set; }

        [MaxLength(500)]
        public string? Observaciones { get; set; }

        [InverseProperty(nameof(DetalleMantenimientos.Mantenimiento))]
        public ICollection<DetalleMantenimientos> Detalles { get; set; }
        = new List<DetalleMantenimientos>();
    }
}
