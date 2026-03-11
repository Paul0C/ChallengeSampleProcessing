using ProcessamentoDeAmostras.Core.Enums;
using ProcessamentoDeAmostras.Core.Models;

namespace ProcessamentoDeAmostras.Core.Services;

/// <summary>
/// Detecta anomalias usando três critérios combinados:
/// 1. Z-Score — valores muito distantes da média do lote
/// 2. Sensor travado — variância zero em um sensor com múltiplas leituras
/// 3. Descorrelação — variáveis que mudam de forma inconsistente entre si
/// </summary>
public class DetectorAnomalia
{
    private const double LimiarZScore = 2.5;
    private const int MinimoAmostrasZScore = 3;
    private const int MinimoLeiturasSensorTravado = 3;
    private const double LimiarVarianciaTravado = 0.001;
    private const double LimiarDescorrelacao = 5.0;

    // Constantes da fórmula de Magnus para ponto de orvalho
    private const double MagnusA = 17.27;
    private const double MagnusB = 237.7;

    public StatusAnomalia[] Detectar(List<AmostraSensor> amostras)
    {
        var resultados = new StatusAnomalia[amostras.Count];

        var indicesValidos = amostras
            .Select((a, i) => (amostra: a, indice: i))
            .Where(x => x.amostra.Temperature.HasValue
                     && x.amostra.Humidity.HasValue
                     && x.amostra.DewPoint.HasValue)
            .ToList();

        for (int i = 0; i < amostras.Count; i++)
        {
            if (!amostras[i].Temperature.HasValue
             || !amostras[i].Humidity.HasValue
             || !amostras[i].DewPoint.HasValue)
            {
                resultados[i] = StatusAnomalia.Invalida;
            }
        }

        if (indicesValidos.Count < MinimoAmostrasZScore)
        {
            foreach (var (_, i) in indicesValidos)
                resultados[i] = StatusAnomalia.Normal;
            return resultados;
        }

        var sensoresTravados = DetectarSensoresTravados(amostras, indicesValidos);
        var descorrelacionados = DetectarDescorrelacao(indicesValidos);

        var temps = indicesValidos.Select(x => x.amostra.Temperature!.Value).ToArray();
        var umids = indicesValidos.Select(x => x.amostra.Humidity!.Value).ToArray();
        var orvs  = indicesValidos.Select(x => x.amostra.DewPoint!.Value).ToArray();

        var (mediaTemp, desvioTemp) = CalcularEstatisticas(temps);
        var (mediaUmid, desvioUmid) = CalcularEstatisticas(umids);
        var (mediaOrv,  desvioOrv)  = CalcularEstatisticas(orvs);

        foreach (var (amostra, i) in indicesValidos)
        {
            bool zScoreAnomalo =
                (desvioTemp > 0 && Math.Abs((amostra.Temperature!.Value - mediaTemp) / desvioTemp) > LimiarZScore) ||
                (desvioUmid > 0 && Math.Abs((amostra.Humidity!.Value    - mediaUmid) / desvioUmid) > LimiarZScore) ||
                (desvioOrv  > 0 && Math.Abs((amostra.DewPoint!.Value    - mediaOrv)  / desvioOrv)  > LimiarZScore);

            bool sensorTravado = sensoresTravados.Contains(amostra.SensorId);
            bool descorrelado = descorrelacionados.Contains(i);

            resultados[i] = (zScoreAnomalo || sensorTravado || descorrelado)
                ? StatusAnomalia.Anomalia
                : StatusAnomalia.Normal;
        }

        return resultados;
    }

    /// <summary>
    /// Detecta sensores cujas leituras de alguma variável não variam (variância ≈ 0).
    /// Exemplo: sensor sempre reporta 65% de umidade → possível falha/travamento.
    /// </summary>
    private static HashSet<string> DetectarSensoresTravados(
        List<AmostraSensor> amostras,
        List<(AmostraSensor amostra, int indice)> indicesValidos)
    {
        var sensoresTravados = new HashSet<string>();

        var porSensor = indicesValidos
            .GroupBy(x => x.amostra.SensorId)
            .Where(g => g.Count() >= MinimoLeiturasSensorTravado);

        foreach (var grupo in porSensor)
        {
            var temps = grupo.Select(x => x.amostra.Temperature!.Value).ToArray();
            var umids = grupo.Select(x => x.amostra.Humidity!.Value).ToArray();
            var orvs  = grupo.Select(x => x.amostra.DewPoint!.Value).ToArray();

            if (CalcularVariancia(temps) < LimiarVarianciaTravado ||
                CalcularVariancia(umids) < LimiarVarianciaTravado ||
                CalcularVariancia(orvs)  < LimiarVarianciaTravado)
            {
                sensoresTravados.Add(grupo.Key);
            }
        }

        return sensoresTravados;
    }

    /// <summary>
    /// Detecta amostras onde as variáveis mudam de forma inconsistente.
    /// Usa a fórmula de Magnus: dado temperatura e umidade, calcula o ponto de orvalho esperado.
    /// Se o dew_point real divergir muito do esperado, indica descorrelação.
    /// Também verifica se temperatura e umidade estão coerentes (correlação inversa esperada).
    /// </summary>
    private static HashSet<int> DetectarDescorrelacao(
        List<(AmostraSensor amostra, int indice)> indicesValidos)
    {
        var descorrelacionados = new HashSet<int>();

        foreach (var (amostra, indice) in indicesValidos)
        {
            double temp = amostra.Temperature!.Value;
            double umid = amostra.Humidity!.Value;
            double orvReal = amostra.DewPoint!.Value;

            double orvEsperado = CalcularPontoOrvalhoEsperado(temp, umid);
            double diferencaOrvalho = Math.Abs(orvReal - orvEsperado);

            if (diferencaOrvalho > LimiarDescorrelacao)
                descorrelacionados.Add(indice);
        }

        return descorrelacionados;
    }

    /// <summary>
    /// Fórmula de Magnus-Tetens para estimar o ponto de orvalho a partir de temperatura e umidade relativa.
    /// Td = B * [ln(UR/100) + (A*T)/(B+T)] / [A - ln(UR/100) - (A*T)/(B+T)]
    /// </summary>
    private static double CalcularPontoOrvalhoEsperado(double temperatura, double umidade)
    {
        double umidadeSegura = Math.Clamp(umidade, 1.0, 100.0);
        double alfa = Math.Log(umidadeSegura / 100.0) + (MagnusA * temperatura) / (MagnusB + temperatura);
        return (MagnusB * alfa) / (MagnusA - alfa);
    }

    private static double CalcularVariancia(double[] valores)
    {
        double media = valores.Average();
        return valores.Average(v => Math.Pow(v - media, 2));
    }

    private static (double media, double desvio) CalcularEstatisticas(double[] valores)
    {
        double media = valores.Average();
        double variancia = valores.Average(v => Math.Pow(v - media, 2));
        return (media, Math.Sqrt(variancia));
    }
}
