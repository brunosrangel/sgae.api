using Microsoft.EntityFrameworkCore;
using Sgae.Domain.Entities;
using Sgae.Infrastructure.Persistence;
using Sgae.Infrastructure.Persistence.Configurations;
using Sgae.Infrastructure.Persistence.Repositories;
using Xunit;

namespace Sgae.Application.Tests.Prontuarios;

public class ProntuarioLiturgicoRepositoryTests
{
    private static AppDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"ProntuarioRepoTests_{Guid.NewGuid()}")
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public void EfCoreModel_DeveMapearJogadasComoJsonbComConverterEComparer()
    {
        // Usa Npgsql options builder apenas para inspecionar metadados relacionais do EF Core sem abrir conexão
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=sgae_metadata_check;Username=postgres;Password=postgres")
            .Options;

        using var context = new AppDbContext(options);
        var entityType = context.Model.FindEntityType(typeof(ProntuarioLiturgico));
        Assert.NotNull(entityType);
        Assert.Equal("ProntuariosLiturgicos", entityType!.GetTableName());

        var jogadasProp = entityType.FindProperty(nameof(ProntuarioLiturgico.Jogadas));
        Assert.NotNull(jogadasProp);
        Assert.Equal("Jogadas", jogadasProp!.GetColumnName());
        Assert.Equal("jsonb", jogadasProp.GetColumnType());
        Assert.NotNull(jogadasProp.GetValueConverter());
        Assert.NotNull(jogadasProp.GetValueComparer());

        var dataRegistroProp = entityType.FindProperty(nameof(ProntuarioLiturgico.DataRegistro));
        Assert.NotNull(dataRegistroProp);
        Assert.Equal("date", dataRegistroProp!.GetColumnType());

        var fk = entityType.GetForeignKeys().Single(f => f.PrincipalEntityType.ClrType == typeof(Lead));
        Assert.Equal(DeleteBehavior.Cascade, fk.DeleteBehavior);
    }

    [Fact]
    public void JogadasJsonbConverter_DeveSerializarEmCamelCaseEDesserializar8Jogadas()
    {
        var entrada = new List<ProntuarioJogada>
        {
            new(1, "1 - Okaran", "Ire", "Abertura favorável", "Qual o caminho?"),
            new(7, "7 - Odi", "Ibi", "Cautela", "Precisa de ebó?")
        };

        var json = ProntuarioLiturgicoConfiguration.SerializeJogadas(entrada);

        Assert.Contains("\"numero\":1", json);
        Assert.Contains("\"odu\":\"1 - Okaran\"", json);
        Assert.Contains("\"polaridade\":\"Ire\"", json);
        Assert.Contains("\"observacao\":\"Abertura favor\\u00E1vel\"", json);
        Assert.Contains("\"pergunta\":\"Qual o caminho?\"", json);

        var restauradas = ProntuarioLiturgicoConfiguration.DeserializeJogadas(json);
        Assert.Equal(8, restauradas.Count);
        Assert.Equal("1 - Okaran", restauradas[0].Odu);
        Assert.Equal("Ire", restauradas[0].Polaridade);
        Assert.Equal("7 - Odi", restauradas[6].Odu);
        Assert.Equal("Ibi", restauradas[6].Polaridade);
        Assert.Equal(string.Empty, restauradas[7].Odu);
    }

    [Fact]
    public async Task Repository_DeveExecutarCrudExistsCountEOrdenacaoCorretamente()
    {
        await using var context = CreateInMemoryContext();
        var leadRepo = new LeadRepository(context);
        var repo = new ProntuarioLiturgicoRepository(context);

        var lead = new Lead("Ana Maria", "11988887777", "ana@teste.com", "São Paulo", "SP");
        await leadRepo.AddAsync(lead);
        await context.SaveChangesAsync();

        var p1 = new ProntuarioLiturgico(
            lead.Id,
            lead.Nome,
            new DateOnly(2026, 10, 10),
            "Sidnei Nogueira",
            new[] { new ProntuarioJogada(1, "1 - Okaran", "Ire", "Obs 1", "Perg 1") },
            "Info 1",
            "Trat 1");

        var p2 = new ProntuarioLiturgico(
            lead.Id,
            lead.Nome,
            new DateOnly(2026, 11, 20),
            "Sidnei Nogueira",
            new[] { new ProntuarioJogada(2, "2 - Ejioko", "Ibi", "Obs 2", "Perg 2") },
            "Info 2",
            "Trat 2");

        await repo.AddAsync(p1);
        await repo.AddAsync(p2);
        await context.SaveChangesAsync();

        Assert.True(await repo.ExistsAsync(p1.Id));
        Assert.Equal(2, await repo.CountByLeadIdAsync(lead.Id));

        var noTracking = await repo.GetByIdNoTrackingAsync(p1.Id);
        Assert.NotNull(noTracking);
        Assert.Equal(8, noTracking!.Jogadas.Count);
        Assert.Equal("1 - Okaran", noTracking.Jogadas[0].Odu);

        var ordered = await repo.GetByLeadIdAsync(lead.Id);
        Assert.Equal(2, ordered.Count);
        Assert.Equal(p2.Id, ordered[0].Id);
        Assert.Equal(p1.Id, ordered[1].Id);

        // Atualiza Jogadas e verifica persistência
        var tracked = await repo.GetByIdAsync(p1.Id);
        Assert.NotNull(tracked);
        tracked!.Atualizar(
            lead.Nome,
            new DateOnly(2026, 11, 25),
            "Sidnei Nogueira",
            new[] { new ProntuarioJogada(8, "8 - Ejionile", "Ire", "Nova obs", "Nova perg") },
            "Info atualizada",
            "Trat atualizado");
        repo.Update(tracked);
        await context.SaveChangesAsync();

        var reloaded = await repo.GetByIdNoTrackingAsync(p1.Id);
        Assert.NotNull(reloaded);
        Assert.Equal("8 - Ejionile", reloaded!.Jogadas[7].Odu);
        Assert.Equal("Ire", reloaded.Jogadas[7].Polaridade);

        // Soft Delete
        repo.Delete(tracked);
        await context.SaveChangesAsync();

        Assert.False(await repo.ExistsAsync(p1.Id));
        Assert.Equal(1, await repo.CountByLeadIdAsync(lead.Id));
    }
}
