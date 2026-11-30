using Sgae.Application.Common.CQRS;
using Sgae.Application.Prontuarios.DTOs;

namespace Sgae.Application.Prontuarios.Queries.GetAllProntuarios;

public record GetAllProntuariosQuery() : IQuery<List<ProntuarioLiturgicoDto>>;
