
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lock_In.Core.Enums;

namespace Lock_In.Core.Entities;

public class PerdidasLlaves
{
    [Key]
    public int PerdidaLlaveId { get; set; }

    [Required]
    public int AsignacionId { get; set; }

    [ForeignKey(nameof(AsignacionId))]
    public Asignaciones Asignacion { get; set; } = null!;

    [Required]
    public int EstudianteId { get; set; }

    [ForeignKey(nameof(EstudianteId))]
    public Estudiantes Estudiante { get; set; } = null!;

    [Required]
    public int LlaveId { get; set; }

    [ForeignKey(nameof(LlaveId))]
    public Llaves Llave { get; set; } = null!;

    [Required]
    public Guid OrigenId { get; set; } = Guid.NewGuid();

    [Required]
    public int NumeroPerdida { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Monto { get; set; }

    [Required]
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    public bool EnviadaRegistro { get; set; }

    public DateTime? FechaEnvio { get; set; }

    public int? PenalizacionRegistroId { get; set; }

    public int IntentosEnvio { get; set; }

    public DateTime? ProximoIntento { get; set; }

    [MaxLength(1000)]
    public string? UltimoError { get; set; }

    public EstadoPenalizacionRegistro? EstadoRegistro { get; set; }

    public DateTime? FechaPagoRegistro { get; set; }

    public DateTime? FechaAnulacionRegistro { get; set; }

    public DateTime? UltimaConsultaRegistro { get; set; }
}
