using System.Threading.Channels;

namespace ProcessamentoDeAmostras.Core.Jobs;

public class CanalUploadAmostras
{
    private readonly Channel<JobUpload> _channel = Channel.CreateUnbounded<JobUpload>();

    public ChannelWriter<JobUpload> Writer => _channel.Writer;
    public ChannelReader<JobUpload> Reader => _channel.Reader;
}
