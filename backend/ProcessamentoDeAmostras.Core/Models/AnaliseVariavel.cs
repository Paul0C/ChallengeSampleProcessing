using ProcessamentoDeAmostras.Core.Enums;

namespace ProcessamentoDeAmostras.Core.Models;

public class AnaliseVariavel
{
    public StatusAnalise Status { get; set; }
    public string? TipoLimite { get; set; } 
    public double? ValorLimite { get; set; }
}
