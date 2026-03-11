using ProcessamentoDeAmostras.Core.Enums;
using ProcessamentoDeAmostras.Core.Models;

namespace ProcessamentoDeAmostras.Core.Services;

public static class RegrasAnalise
{
    private record FaixaLimite(double? Max, double? Min);
    private record ConfigLimiar(FaixaLimite Alerta, FaixaLimite Critico);

    private static readonly Dictionary<string, ConfigLimiar> Limiares = new()
    {
        ["temperature"] = new(
            Alerta:  new(Max: 30.0, Min: 15.0),
            Critico: new(Max: 35.0, Min: 10.0)),

        ["humidity"] = new(
            Alerta:  new(Max: 70.0, Min: 40.0),
            Critico: new(Max: 80.0, Min: 30.0)),

        ["dew_point"] = new(
            Alerta:  new(Max: 22.0, Min: null),
            Critico: new(Max: 25.0, Min: null))
    };

    public static AnaliseVariavel Analisar(string variavelAmostra, double? valor)
    {
        if (!valor.HasValue)
            return new AnaliseVariavel { Status = StatusAnalise.Invalida };

        var cfg = Limiares[variavelAmostra];

        if (cfg.Critico.Max.HasValue && valor.Value > cfg.Critico.Max.Value)
            return new AnaliseVariavel { Status = StatusAnalise.Critico, TipoLimite = "max", ValorLimite = cfg.Critico.Max.Value };

        if (cfg.Critico.Min.HasValue && valor.Value < cfg.Critico.Min.Value)
            return new AnaliseVariavel { Status = StatusAnalise.Critico, TipoLimite = "min", ValorLimite = cfg.Critico.Min.Value };

        if (cfg.Alerta.Max.HasValue && valor.Value > cfg.Alerta.Max.Value)
            return new AnaliseVariavel { Status = StatusAnalise.Alerta, TipoLimite = "max", ValorLimite = cfg.Alerta.Max.Value };

        if (cfg.Alerta.Min.HasValue && valor.Value < cfg.Alerta.Min.Value)
            return new AnaliseVariavel { Status = StatusAnalise.Alerta, TipoLimite = "min", ValorLimite = cfg.Alerta.Min.Value };

        return new AnaliseVariavel { Status = StatusAnalise.Normal };
    }
}
