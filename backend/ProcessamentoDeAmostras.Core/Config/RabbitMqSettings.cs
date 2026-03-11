namespace ProcessamentoDeAmostras.Core.Config;

public class RabbitMqSettings
{
    public const string SectionName = "RabbitMq";

    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string QueueName { get; set; } = "log_notifications";
    public string ExchangeName { get; set; } = "amostras.notifications";
    public string RoutingKey { get; set; } = "amostra.alerta";
}
