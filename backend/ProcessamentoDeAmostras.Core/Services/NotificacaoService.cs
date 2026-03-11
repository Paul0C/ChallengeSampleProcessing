using System.Text;
using System.Text.Json;
using ProcessamentoDeAmostras.Core.Common;
using ProcessamentoDeAmostras.Core.Config;
using ProcessamentoDeAmostras.Core.Enums;
using ProcessamentoDeAmostras.Core.Interface;
using ProcessamentoDeAmostras.Core.Models;
using RabbitMQ.Client;

namespace ProcessamentoDeAmostras.Core.Services;

public class NotificacaoService(RabbitMqSettings settings) : INotificacaoService
{
    private readonly RabbitMqSettings _settings = settings;
    private IConnection? _connection;
    private IChannel? _channel;
    private bool _initialized;
    private readonly SemaphoreSlim _semaphore = new(1, 1);


    public async Task PublicarNotificacaoAsync(ResultadoAnaliseAmostra resultado, CancellationToken cancellationToken = default)
    {
        if (!DeveNotificar(resultado))
            return;

        var motivo = ObterMotivo(resultado);

        var mensagem = new
        {
            sensor_id = resultado.SensorId,
            timestamp = resultado.Timestamp,
            motivo
        };

        try
        {
            if(!_initialized) await InicializarAsync(cancellationToken);

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(mensagem));
            var props = new BasicProperties
            {
                ContentType = "application/json",
                DeliveryMode = DeliveryModes.Persistent
            };

            await _channel!.BasicPublishAsync(
                exchange: _settings.ExchangeName,
                routingKey: _settings.RoutingKey,
                mandatory: false,
                basicProperties: props,
                body: body,
                cancellationToken: cancellationToken);

            
        }
        catch (Exception ex)
        {
            _initialized = false;
            _channel = null;
            _connection = null;
        }
    }

    private static bool DeveNotificar(ResultadoAnaliseAmostra resultado)
    {
        var analise = resultado.Analise;
        if (analise is null) return false;

        bool temCritico =
            analise.Temperatura.Status == StatusAnalise.Critico ||
            analise.Umidade.Status == StatusAnalise.Critico ||
            analise.PontoOrvalho.Status == StatusAnalise.Critico;

        bool temAnomalia = analise.Anomalia.Status == StatusAnomalia.Anomalia;

        return temCritico || temAnomalia;
    }

    private static string ObterMotivo(ResultadoAnaliseAmostra resultado)
    {
        var analise = resultado.Analise;

        bool temCritico =
            analise.Temperatura.Status == StatusAnalise.Critico ||
            analise.Umidade.Status == StatusAnalise.Critico ||
            analise.PontoOrvalho.Status == StatusAnalise.Critico;

        bool temAnomalia = analise.Anomalia.Status == StatusAnomalia.Anomalia;

        if (temCritico && temAnomalia)
            return "critical,anomaly";

        return temCritico ? "critical" : "anomaly";
    }

    private async Task InicializarAsync(CancellationToken cancellationToken)
    {

        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            if (_initialized) return;

            var factory = new ConnectionFactory
            {
                HostName = _settings.HostName,
                Port = _settings.Port,
                UserName = _settings.UserName,
                Password = _settings.Password
            };

            _connection = await factory.CreateConnectionAsync(cancellationToken);
            _channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);

            await _channel.ExchangeDeclareAsync(
                exchange: _settings.ExchangeName,
                type: ExchangeType.Direct,
                durable: true,
                autoDelete: false,
                cancellationToken: cancellationToken);

            await _channel.QueueDeclareAsync(
                queue: _settings.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                cancellationToken: cancellationToken);

            await _channel.QueueBindAsync(
                queue: _settings.QueueName,
                exchange: _settings.ExchangeName,
                routingKey: _settings.RoutingKey,
                cancellationToken: cancellationToken);

            _initialized = true;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel is not null)
        {
            await _channel.CloseAsync();
            _channel.Dispose();
        }

        if (_connection is not null)
        {
            await _connection.CloseAsync();
            _connection.Dispose();
        }

        _semaphore.Dispose();
        GC.SuppressFinalize(this);
    }
}
