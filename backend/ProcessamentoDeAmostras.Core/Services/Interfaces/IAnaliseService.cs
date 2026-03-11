using ProcessamentoDeAmostras.Core.Common;
using ProcessamentoDeAmostras.Core.Enums;
using ProcessamentoDeAmostras.Core.Jobs;
using ProcessamentoDeAmostras.Core.Models;

namespace ProcessamentoDeAmostras.Core.Services.Interfaces;

public interface IAnaliseService
{
    RespostaApi<List<ResultadoAnaliseAmostra>> ObterResultados(string jobId);
    RespostaApi<StatusJobDto> ObterJob(string jobId);
    Task<RespostaApi<string>> IniciarAnaliseAsync(List<AmostraSensor> amostras, CancellationToken cancellationToken = default);
    ResultadoAnaliseAmostra Analisar(AmostraSensor amostra, StatusAnomalia statusAnomalia);
    Task ProcessarAmostras(JobUpload job, CancellationToken stoppingToken);
}