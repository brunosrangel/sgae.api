using Microsoft.EntityFrameworkCore;
using Sgae.Domain.Entities;
using Sgae.Domain.Repositories;

namespace Sgae.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implementação EF Core do padrão Repository para ProntuarioLiturgico (PostgreSQL com coluna JSONB para Jogadas).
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

    public async Task<ProntuarioLiturgico?> GetByIdNoTrackingAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Context.ProntuariosLiturgicos
            .AsNoTracking()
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

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Context.ProntuariosLiturgicos
            .AsNoTracking()
            .AnyAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<int> CountByLeadIdAsync(Guid leadId, CancellationToken cancellationToken = default)
    {
        return await Context.ProntuariosLiturgicos
            .AsNoTracking()
            .CountAsync(p => p.LeadId == leadId, cancellationToken);
    }

    public override void Update(ProntuarioLiturgico entity)
    {
        base.Update(entity);
        Context.Entry(entity).Property(p => p.Jogadas).IsModified = true;
    }
}
