namespace ProcessamentoDeAmostras.Core.Common;

public class RespostaApi<T>
{
    public bool Sucesso { get; init; }
    public T? Dados { get; init; }
    public string? Mensagem { get; init; }

    public static RespostaApi<T> Ok(T dados, string? mensagem = null) =>
        new() { Sucesso = true, Dados = dados, Mensagem = mensagem };

    public static RespostaApi<T> Falha(string mensagem) =>
        new() { Sucesso = false, Mensagem = mensagem };
}
