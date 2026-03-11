using System.Collections.Concurrent;
using ProcessamentoDeAmostras.Core.Models;

namespace ProcessamentoDeAmostras.Core.Jobs;

public class ArmazenamentoJobs
{
    private readonly ConcurrentDictionary<string, EstadoJob> _jobs = new();

    public string CriarJob(int totalAmostras)
    {
        var jobId = Guid.NewGuid().ToString();
        _jobs[jobId] = new EstadoJob { JobId = jobId, TotalAmostras = totalAmostras };
        return jobId;
    }

    public EstadoJob? Obter(string jobId) =>
        _jobs.TryGetValue(jobId, out var estado) ? estado : null;
}
