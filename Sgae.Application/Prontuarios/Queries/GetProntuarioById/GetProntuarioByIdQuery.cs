using Sgae.Application.Common.CQRS;
using Sgae.Application.Prontuarios.DTOs;

namespace Sgae.Application.Prontuarios.Queries.GetProntuarioById;

public record GetProntuarioByIdQuery(Guid Id) : IQuery<ProntuarioLiturgicoDto?>;
