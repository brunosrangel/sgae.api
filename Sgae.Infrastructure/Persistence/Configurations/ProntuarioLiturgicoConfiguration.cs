using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Sgae.Domain.Entities;

namespace Sgae.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuração EF Core dedicada da entidade ProntuarioLiturgico para PostgreSQL,
/// incluindo mapeamento explícito da coluna JSONB para a propriedade Jogadas,
/// ValueConverter/ValueComparer para detecção de alterações, relacionamento 1:N com Lead
/// e índices compostos para ordenação decrescente por data.
/// </summary>
public class ProntuarioLiturgicoConfiguration : IEntityTypeConfiguration<ProntuarioLiturgico>
{
    public static readonly JsonSerializerOptions JogadasJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public void Configure(EntityTypeBuilder<ProntuarioLiturgico> builder)
    {
        builder.ToTable("ProntuariosLiturgicos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.LeadId)
            .IsRequired();

        builder.Property(p => p.LeadNome)
            .HasMaxLength(200)
            .IsRequired(false);

        builder.Property(p => p.DataRegistro)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(p => p.Sacerdote)
            .HasMaxLength(150)
            .IsRequired()
            .HasDefaultValue(ProntuarioLiturgico.SacerdotePadrao);

        var jogadasConverter = new ValueConverter<List<ProntuarioJogada>, string>(
            v => SerializeJogadas(v),
            v => DeserializeJogadas(v)
        );

        var jogadasComparer = new ValueComparer<List<ProntuarioJogada>>(
            (c1, c2) => c1 != null && c2 != null ? c1.SequenceEqual(c2) : c1 == c2,
            c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            c => c.Select(j => new ProntuarioJogada(j.Numero, j.Odu, j.Polaridade, j.Observacao, j.Pergunta)).ToList()
        );

        builder.Property(p => p.Jogadas)
            .HasColumnName("Jogadas")
            .HasColumnType("jsonb")
            .HasConversion(jogadasConverter)
            .IsRequired()
            .HasDefaultValueSql("'[]'::jsonb")
            .Metadata.SetValueComparer(jogadasComparer);

        builder.Property(p => p.InformacoesGerais)
            .HasColumnType("text")
            .IsRequired()
            .HasDefaultValue(string.Empty);

        builder.Property(p => p.Tratamentos)
            .HasColumnType("text")
            .IsRequired()
            .HasDefaultValue(string.Empty);

        builder.Property(p => p.CriadoEm)
            .IsRequired();

        builder.Property(p => p.AtualizadoEm)
            .IsRequired();

        // Relacionamento 1:N entre Lead e ProntuarioLiturgico com ON DELETE CASCADE
        builder.HasOne(p => p.Lead)
            .WithMany(l => l.Prontuarios)
            .HasForeignKey(p => p.LeadId)
            .OnDelete(DeleteBehavior.Cascade);

        // Índices de consulta e ordenação decrescente por data de registro / atualização
        builder.HasIndex(p => p.LeadId)
            .HasDatabaseName("IX_ProntuariosLiturgicos_LeadId");

        builder.HasIndex(p => new { p.LeadId, p.DataRegistro, p.AtualizadoEm })
            .IsDescending(false, true, true)
            .HasDatabaseName("IX_ProntuariosLiturgicos_LeadId_DataRegistro_AtualizadoEm");

        builder.HasIndex(p => new { p.DataRegistro, p.AtualizadoEm })
            .IsDescending(true, true)
            .HasDatabaseName("IX_ProntuariosLiturgicos_DataRegistro_AtualizadoEm");

        builder.HasQueryFilter(p => !p.IsDeleted);
    }

    public static string SerializeJogadas(List<ProntuarioJogada>? jogadas)
    {
        return JsonSerializer.Serialize(
            ProntuarioLiturgico.NormalizarJogadas(jogadas),
            JogadasJsonOptions);
    }

    public static List<ProntuarioJogada> DeserializeJogadas(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return ProntuarioLiturgico.CriarJogadasVazias();
        }

        var deserialized = JsonSerializer.Deserialize<List<ProntuarioJogada>>(json, JogadasJsonOptions);
        return ProntuarioLiturgico.NormalizarJogadas(deserialized);
    }
}
