using Sgae.Application.Common.CQRS;
using Sgae.Application.Prontuarios.DTOs;
using Sgae.Domain.Repositories;

namespace Sgae.Application.Prontuarios.Queries.GetProntuarioById;

public class GetProntuarioByIdQueryHandler : IQueryHandler<GetProntuarioByIdQuery, ProntuarioLiturgicoDto?>
{
    private readonly IProntuarioLiturgicoRepository _prontuarioRepository;

    public GetProntuarioByIdQueryHandler(IProntuarioLiturgicoRepository prontuarioRepository)
    {
        _prontuarioRepository = prontuarioRepository ?? throw new ArgumentNullException(nameof(prontuarioRepository));
    }

    public async Task<ProntuarioLiturgicoDto?> Handle(GetProntuarioByIdQuery request, CancellationToken cancellationToken)
    {
        var prontuario = await _prontuarioRepository.GetByIdNoTrackingAsync(request.Id, cancellationToken);
        return prontuario == null ? null : ProntuarioLiturgicoDto.FromEntity(prontuario);
    }
}
