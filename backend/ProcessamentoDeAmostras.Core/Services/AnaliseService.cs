using ProcessamentoDeAmostras.Core.Common;
using ProcessamentoDeAmostras.Core.Enums;
using ProcessamentoDeAmostras.Core.Jobs;
using ProcessamentoDeAmostras.Core.Interface;
using ProcessamentoDeAmostras.Core.Models;
using ProcessamentoDeAmostras.Core.Services.Interfaces;

namespace ProcessamentoDeAmostras.Core.Services;

public class AnaliseService(CanalUploadAmostras canal, ArmazenamentoJobs armazenamento, DetectorAnomalia detector, INotificacaoService notificacaoService) : IAnaliseService
{
    private readonly CanalUploadAmostras _canal = canal;
    private readonly ArmazenamentoJobs _armazenamento = armazenamento;
    private readonly INotificacaoService _notificacaoService = notificacaoService;
    public async Task<RespostaApi<string>> IniciarAnaliseAsync(List<AmostraSensor> amostras, CancellationToken cancellationToken = default)
    {
        if(_canal.Reader.Count > 0)
            return RespostaApi<string>.Falha("Já existe um job em processamento. Por favor, aguarde a conclusão antes de enviar novas amostras.");

        string jobId = _armazenamento.CriarJob(amostras.Count);
        await _canal.Writer.WriteAsync(new JobUpload(jobId, amostras), cancellationToken);
        return RespostaApi<string>.Ok(jobId, $"{amostras.Count} amostras recebidas para análise.");
    }

    public RespostaApi<StatusJobDto> ObterJob(string jobId)
    {
        var estado = _armazenamento.Obter(jobId);
        if (estado is null)
            return RespostaApi<StatusJobDto>.Falha($"Job '{jobId}' não encontrado.");
        return RespostaApi<StatusJobDto>.Ok(StatusJobDto.FromEstado(estado));
    }

    public RespostaApi<List<ResultadoAnaliseAmostra>> ObterResultados(string jobId)
    {
        var estado = _armazenamento.Obter(jobId);
        if (estado is null)
            return RespostaApi<List<ResultadoAnaliseAmostra>>.Falha($"Job '{jobId}' não encontrado.");

        if (estado.Status != StatusJob.Concluido)
            return RespostaApi<List<ResultadoAnaliseAmostra>>.Falha($"Job ainda não finalizado. Status atual: {estado.Status}.");

        var resultados = estado.Resultados
            .OrderBy(r => r.Timestamp)
            .ToList();
        return RespostaApi<List<ResultadoAnaliseAmostra>>.Ok(resultados, $"Total de amostras: {resultados.Count}.");
    }

    public ResultadoAnaliseAmostra Analisar(AmostraSensor amostra, StatusAnomalia statusAnomalia)
    {
        return new ResultadoAnaliseAmostra
        {
            SensorId            = amostra.SensorId,
            Type                = amostra.Type,
            Timestamp           = amostra.Timestamp,
            Temperature         = amostra.Temperature,
            Humidity            = amostra.Humidity,
            DewPoint            = amostra.DewPoint,
            Analise = new AnaliseAmostras
            {
                Temperatura  = RegrasAnalise.Analisar("temperature",  amostra.Temperature),
                Umidade      = RegrasAnalise.Analisar("humidity",     amostra.Humidity),
                PontoOrvalho = RegrasAnalise.Analisar("dew_point",    amostra.DewPoint),
                Anomalia     = new ResultadoAnomalia { Status = statusAnomalia }
            }
        };
    }

    public async Task ProcessarAmostras(JobUpload job, CancellationToken stoppingToken)
    {
        var estado = armazenamento.Obter(job.JobId);
        if (estado is null) return;

        estado.Status = StatusJob.Processando;

        try
        {
            var statusAnomalias = detector.Detectar(job.Amostras);

            for (int i = 0; i < job.Amostras.Count; i++)
            {
                var resultado = Analisar(job.Amostras[i], statusAnomalias[i]);
                estado.Resultados.Add(resultado);
                await _notificacaoService.PublicarNotificacaoAsync(resultado, stoppingToken);
                estado.IncrementarProcessadas();
                await Task.Delay(10, stoppingToken);
            }

            estado.Status = StatusJob.Concluido;
            estado.ConcluidoEm = DateTime.UtcNow;
        }
        catch (Exception)
        {
            estado.Status = StatusJob.Falha;
        }    
    }
}
