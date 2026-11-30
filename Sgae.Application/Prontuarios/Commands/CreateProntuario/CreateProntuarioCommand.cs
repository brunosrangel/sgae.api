using Sgae.Application.Common.CQRS;
using Sgae.Application.Prontuarios.DTOs;

namespace Sgae.Application.Prontuarios.Commands.CreateProntuario;

public record CreateProntuarioCommand(
    Guid LeadId,
    string? LeadNome,
    string? DataRegistro,
    string? Sacerdote,
    List<ProntuarioJogadaInputDto>? Jogadas,
    string? InformacoesGerais,
    string? Tratamentos
) : ICommand<ProntuarioLiturgicoDto>;
