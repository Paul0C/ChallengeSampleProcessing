using ProcessamentoDeAmostras.Core.Models;

namespace ProcessamentoDeAmostras.Core.Jobs;

public record JobUpload(string JobId, List<AmostraSensor> Amostras);
