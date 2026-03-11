using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using ProcessamentoDeAmostras.Core.Common;
using ProcessamentoDeAmostras.Core.Models;
using ProcessamentoDeAmostras.Core.Services.Interfaces;

namespace ProcessamentoDeAmostras.Api.Controllers;

[ApiController]
[Route("api/amostras")]
public class AmostrasController(IAnaliseService analiseService) : ControllerBase
{

    private readonly IAnaliseService _analiseService = analiseService;
    
    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload(IFormFile arquivo)
    {
        if (arquivo is null || arquivo.Length == 0)
            return BadRequest(RespostaApi<object>.Falha("Arquivo inválido ou vazio."));

        List<AmostraSensor> amostras;
        try
        {
            await using var stream = arquivo.OpenReadStream();
            amostras = await JsonSerializer.DeserializeAsync<List<AmostraSensor>>(stream)
                ?? throw new InvalidDataException();
        }
        catch (Exception ex)
        {
            return BadRequest(RespostaApi<object>.Falha("Arquivo JSON inválido: " + ex.Message));
        }

        var resultado = await _analiseService.IniciarAnaliseAsync(amostras);

        if (!resultado.Sucesso)
            return Conflict(resultado);

        return Accepted(RespostaApi<object>.Ok(new { JobId = resultado.Dados }, resultado.Mensagem));
    }

    [HttpGet("status/{jobId}")]
    public IActionResult ObterStatus(string jobId)
    {
        var estado = _analiseService.ObterJob(jobId);
        if (!estado.Sucesso)
            return NotFound(estado);

        return Ok(estado);
    }

    [HttpGet("resultados/{jobId}")]
    public IActionResult ObterResultados(string jobId)
    {
        var retorno = _analiseService.ObterResultados(jobId);

        if (!retorno.Sucesso)
            return BadRequest(retorno);

        return Ok(retorno);
    }
}
