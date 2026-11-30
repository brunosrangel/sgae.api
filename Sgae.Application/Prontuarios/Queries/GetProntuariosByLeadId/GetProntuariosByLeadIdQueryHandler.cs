using Sgae.Application.Common.CQRS;
using Sgae.Application.Prontuarios.DTOs;
using Sgae.Domain.Repositories;

namespace Sgae.Application.Prontuarios.Queries.GetProntuariosByLeadId;

public class GetProntuariosByLeadIdQueryHandler : IQueryHandler<GetProntuariosByLeadIdQuery, List<ProntuarioLiturgicoDto>>
{
    private readonly IProntuarioLiturgicoRepository _prontuarioRepository;

    public GetProntuariosByLeadIdQueryHandler(IProntuarioLiturgicoRepository prontuarioRepository)
    {
        _prontuarioRepository = prontuarioRepository ?? throw new ArgumentNullException(nameof(prontuarioRepository));
    }

    public async Task<List<ProntuarioLiturgicoDto>> Handle(GetProntuariosByLeadIdQuery request, CancellationToken cancellationToken)
    {
        var prontuarios = await _prontuarioRepository.GetByLeadIdAsync(request.LeadId, cancellationToken);
        return prontuarios.Select(ProntuarioLiturgicoDto.FromEntity).ToList();
    }
}
