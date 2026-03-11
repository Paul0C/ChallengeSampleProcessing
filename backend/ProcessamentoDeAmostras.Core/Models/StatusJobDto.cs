using ProcessamentoDeAmostras.Core.Enums;

namespace ProcessamentoDeAmostras.Core.Models;

public class StatusJobDto
{
    public string JobId { get; init; } = string.Empty;
    public StatusJob Status { get; init; }
    public DateTime CriadoEm { get; init; }
    public DateTime? ConcluidoEm { get; init; }
    public int TotalAmostras { get; init; }
    public int AmostrasProcessadas { get; init; }

    public static StatusJobDto FromEstado(EstadoJob estado) => new()
    {
        JobId = estado.JobId,
        Status = estado.Status,
        CriadoEm = estado.CriadoEm,
        ConcluidoEm = estado.ConcluidoEm,
        TotalAmostras = estado.TotalAmostras,
        AmostrasProcessadas = estado.AmostrasProcessadas
    };
}
