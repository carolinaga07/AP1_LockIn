using Lock_In.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Lock_In.Core.Entities
{
    public class DetalleMantenimientos
    {
        [Key]
        public int DetalleMantenimientoId { get; set; }

        [Required]
        public int MantenimientoId { get; set; }

        [ForeignKey(nameof(MantenimientoId))]
        [InverseProperty(nameof(Mantenimientos.Detalles))]
        public Mantenimientos? Mantenimiento { get; set; }

        [Required]
        public int CasilleroId { get; set; }

        [ForeignKey(nameof(CasilleroId))]
        public Casilleros? Casillero { get; set; }

        public int? DetalleInspeccionId { get; set; }

        [ForeignKey(nameof(DetalleInspeccionId))]
        public DetalleInspecciones? DetalleInspeccion { get; set; }

        [Required]
        public TipoMantenimiento TipoMantenimiento { get; set; }
            = TipoMantenimiento.Otro;

        [MaxLength(300)]
        public string? Motivo { get; set; }

        [MaxLength(500)]
        public string? DescripcionTrabajo { get; set; }

        [MaxLength(500)]
        public string? Observaciones { get; set; }

        public bool? ReparacionExitosa { get; set; }
    }
}
