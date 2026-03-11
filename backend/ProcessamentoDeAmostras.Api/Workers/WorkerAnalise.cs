using ProcessamentoDeAmostras.Core.Enums;
using ProcessamentoDeAmostras.Core.Jobs;
using ProcessamentoDeAmostras.Core.Interface;
using ProcessamentoDeAmostras.Core.Services;
using ProcessamentoDeAmostras.Core.Services.Interfaces;

namespace ProcessamentoDeAmostras.Api.Workers;

public class WorkerAnalise(
    CanalUploadAmostras canal,
    IAnaliseService analiseService) : BackgroundService
{
    private readonly IAnaliseService _analiseService = analiseService;
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var job in canal.Reader.ReadAllAsync(stoppingToken))
        {
           await _analiseService.ProcessarAmostras(job, stoppingToken);
        }
    }
}
