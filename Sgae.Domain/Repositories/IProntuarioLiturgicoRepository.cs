using Sgae.Domain.Entities;

namespace Sgae.Domain.Repositories;

/// <summary>
/// Repositório para gestão dos Prontuários Litúrgicos de 8 Jogadas.
/// </summary>
public interface IProntuarioLiturgicoRepository : IRepository<ProntuarioLiturgico>
{
    Task<List<ProntuarioLiturgico>> GetAllOrderedAsync(CancellationToken cancellationToken = default);
    Task<List<ProntuarioLiturgico>> GetByLeadIdAsync(Guid leadId, CancellationToken cancellationToken = default);
}
