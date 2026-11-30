using Microsoft.EntityFrameworkCore;
using Sgae.Domain.Entities;
using Sgae.Domain.Repositories;

namespace Sgae.Infrastructure.Persistence.Repositories;

/// <summary>
/// Repositório EF Core para Prontuários Litúrgicos de 8 Jogadas.
/// </summary>
public class ProntuarioLiturgicoRepository : Repository<ProntuarioLiturgico>, IProntuarioLiturgicoRepository
{
    public ProntuarioLiturgicoRepository(AppDbContext context) : base(context)
    {
    }

    public override async Task<ProntuarioLiturgico?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Context.ProntuariosLiturgicos
            .Include(p => p.Lead)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<List<ProntuarioLiturgico>> GetAllOrderedAsync(CancellationToken cancellationToken = default)
    {
        return await Context.ProntuariosLiturgicos
            .AsNoTracking()
            .Include(p => p.Lead)
            .OrderByDescending(p => p.DataRegistro)
            .ThenByDescending(p => p.AtualizadoEm)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ProntuarioLiturgico>> GetByLeadIdAsync(Guid leadId, CancellationToken cancellationToken = default)
    {
        return await Context.ProntuariosLiturgicos
            .AsNoTracking()
            .Include(p => p.Lead)
            .Where(p => p.LeadId == leadId)
            .OrderByDescending(p => p.DataRegistro)
            .ThenByDescending(p => p.AtualizadoEm)
            .ToListAsync(cancellationToken);
    }
}
