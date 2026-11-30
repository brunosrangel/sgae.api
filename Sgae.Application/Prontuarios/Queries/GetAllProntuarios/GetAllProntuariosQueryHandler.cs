using Sgae.Application.Common.CQRS;
using Sgae.Application.Prontuarios.DTOs;
using Sgae.Domain.Repositories;

namespace Sgae.Application.Prontuarios.Queries.GetAllProntuarios;

public class GetAllProntuariosQueryHandler : IQueryHandler<GetAllProntuariosQuery, List<ProntuarioLiturgicoDto>>
{
    private readonly IProntuarioLiturgicoRepository _prontuarioRepository;

    public GetAllProntuariosQueryHandler(IProntuarioLiturgicoRepository prontuarioRepository)
    {
        _prontuarioRepository = prontuarioRepository ?? throw new ArgumentNullException(nameof(prontuarioRepository));
    }

    public async Task<List<ProntuarioLiturgicoDto>> Handle(GetAllProntuariosQuery request, CancellationToken cancellationToken)
    {
        var prontuarios = await _prontuarioRepository.GetAllOrderedAsync(cancellationToken);
        return prontuarios.Select(ProntuarioLiturgicoDto.FromEntity).ToList();
    }
}
