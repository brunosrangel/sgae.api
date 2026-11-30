using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sgae.Application.Prontuarios.Commands.CreateProntuario;
using Sgae.Application.Prontuarios.Commands.DeleteProntuario;
using Sgae.Application.Prontuarios.Commands.UpdateProntuario;
using Sgae.Application.Prontuarios.DTOs;
using Sgae.Application.Prontuarios.Queries.GetAllProntuarios;
using Sgae.Application.Prontuarios.Queries.GetProntuarioById;
using Sgae.Application.Prontuarios.Queries.GetProntuariosByLeadId;

namespace Sgae.API.Controllers;

/// <summary>
/// Controller responsável pelos endpoints do Prontuário Litúrgico de 8 Jogadas (Ilê Axé Sangô / CCRIAS).
/// Permite múltiplos prontuários por consulente (histórico por data — relação 1:N com Lead).
/// </summary>
[Authorize(Roles = "Admin,Secretaria,Sacerdote")]
[ApiController]
[Route("api/prontuarios")]
public class ProntuariosController : ControllerBase
{
    private readonly ISender _sender;

    public ProntuariosController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Lista todos os prontuários litúrgicos ordenados por data de registro e atualização decrescentes.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<ProntuarioLiturgicoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProntuarioLiturgicoDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAllProntuariosQuery(), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Lista todos os prontuários litúrgicos de um consulente específico ordenados por data decrescente.
    /// Retorna 200 OK com lista vazia ([]) caso o consulente ainda não possua registros.
    /// </summary>
    [HttpGet("lead/{leadId:guid}")]
    [ProducesResponseType(typeof(List<ProntuarioLiturgicoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProntuarioLiturgicoDto>>> GetByLeadId(
        Guid leadId,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetProntuariosByLeadIdQuery(leadId), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Busca um prontuário litúrgico específico pelo seu ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProntuarioLiturgicoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProntuarioLiturgicoDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetProntuarioByIdQuery(id), cancellationToken);
        if (result == null)
        {
            return NotFound(new { message = $"Prontuário litúrgico com ID '{id}' não foi encontrado." });
        }

        return Ok(result);
    }

    /// <summary>
    /// Cria um novo prontuário litúrgico de 8 jogadas para um consulente.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProntuarioLiturgicoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProntuarioLiturgicoDto>> Create(
        [FromBody] ProntuarioUpsertRequestDto request,
        CancellationToken cancellationToken)
    {
        var command = new CreateProntuarioCommand(
            LeadId: request.LeadId,
            LeadNome: request.LeadNome,
            DataRegistro: request.DataRegistro,
            Sacerdote: request.Sacerdote,
            Jogadas: request.Jogadas,
            InformacoesGerais: request.InformacoesGerais,
            Tratamentos: request.Tratamentos);

        var created = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Atualiza um prontuário litúrgico existente pelo ID.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ProntuarioLiturgicoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProntuarioLiturgicoDto>> Update(
        Guid id,
        [FromBody] ProntuarioUpsertRequestDto request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateProntuarioCommand(
            Id: id,
            LeadId: request.LeadId == Guid.Empty ? null : request.LeadId,
            LeadNome: request.LeadNome,
            DataRegistro: request.DataRegistro,
            Sacerdote: request.Sacerdote,
            Jogadas: request.Jogadas,
            InformacoesGerais: request.InformacoesGerais,
            Tratamentos: request.Tratamentos);

        var updated = await _sender.Send(command, cancellationToken);
        return Ok(updated);
    }

    /// <summary>
    /// Exclui um prontuário litúrgico pelo ID.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteProntuarioCommand(id), cancellationToken);
        return NoContent();
    }
}
