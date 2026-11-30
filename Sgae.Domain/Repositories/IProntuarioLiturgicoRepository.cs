using Sgae.Domain.Entities;

namespace Sgae.Domain.Repositories;

/// <summary>
/// Contrato de repositório para gestão dos Prontuários Litúrgicos de 8 Jogadas.
/// </summary>
public interface IProntuarioLiturgicoRepository : IRepository<ProntuarioLiturgico>
{
    Task<ProntuarioLiturgico?> GetByIdNoTrackingAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<ProntuarioLiturgico>> GetAllOrderedAsync(CancellationToken cancellationToken = default);
    Task<List<ProntuarioLiturgico>> GetByLeadIdAsync(Guid leadId, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<int> CountByLeadIdAsync(Guid leadId, CancellationToken cancellationToken = default);
}
