using System.Collections.Concurrent;
using ProcessamentoDeAmostras.Core.Enums;

namespace ProcessamentoDeAmostras.Core.Models;

public class EstadoJob
{
    private int _amostrasProcessadas;

    public string JobId { get; init; } = string.Empty;
    public StatusJob Status { get; set; } = StatusJob.Pendente;
    public DateTime CriadoEm { get; init; } = DateTime.UtcNow;
    public DateTime? ConcluidoEm { get; set; }
    public int TotalAmostras { get; init; }
    public int AmostrasProcessadas => _amostrasProcessadas;
    public ConcurrentBag<ResultadoAnaliseAmostra> Resultados { get; } = [];

    public void IncrementarProcessadas() => Interlocked.Increment(ref _amostrasProcessadas);
}
