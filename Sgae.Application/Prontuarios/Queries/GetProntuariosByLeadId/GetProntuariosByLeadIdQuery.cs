using Sgae.Application.Common.CQRS;
using Sgae.Application.Prontuarios.DTOs;

namespace Sgae.Application.Prontuarios.Queries.GetProntuariosByLeadId;

public record GetProntuariosByLeadIdQuery(Guid LeadId) : IQuery<List<ProntuarioLiturgicoDto>>;
