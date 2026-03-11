namespace ProcessamentoDeAmostras.Core.Models;

public class AnaliseAmostras
{
    public AnaliseVariavel Temperatura { get; set; } = null!;
    public AnaliseVariavel Umidade { get; set; } = null!;
    public AnaliseVariavel PontoOrvalho { get; set; } = null!;
    public ResultadoAnomalia Anomalia { get; set; } = null!;
}