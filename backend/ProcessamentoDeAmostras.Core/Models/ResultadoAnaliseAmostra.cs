using System.Text.Json.Serialization;

namespace ProcessamentoDeAmostras.Core.Models;

public class ResultadoAnaliseAmostra
{
    [JsonPropertyName("sensor_id")]
    public string SensorId { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("timestamp")]
    public DateTime? Timestamp { get; set; }

    [JsonPropertyName("temperature")]
    public double? Temperature { get; set; }

    [JsonPropertyName("humidity")]
    public double? Humidity { get; set; }

    [JsonPropertyName("dew_point")]
    public double? DewPoint { get; set; }

    public AnaliseAmostras Analise { get; set; }

}
