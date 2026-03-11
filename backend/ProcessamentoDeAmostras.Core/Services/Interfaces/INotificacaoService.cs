using ProcessamentoDeAmostras.Core.Models;

namespace ProcessamentoDeAmostras.Core.Interface;

public interface INotificacaoService : IAsyncDisposable
{
    Task PublicarNotificacaoAsync(ResultadoAnaliseAmostra resultado, CancellationToken cancellationToken = default);
}
