using Sgae.Domain.Entities;

namespace Sgae.Application.Prontuarios.DTOs;

/// <summary>
/// Contrato de resposta JSON (camelCase) do Prontuário Litúrgico de 8 Jogadas consumido pelo frontend.
/// </summary>
public class ProntuarioLiturgicoDto
{
    public Guid Id { get; set; }
    public Guid LeadId { get; set; }
    public string? LeadNome { get; set; }
    public string DataRegistro { get; set; } = string.Empty;
    public string Sacerdote { get; set; } = ProntuarioLiturgico.SacerdotePadrao;
    public List<ProntuarioJogadaDto> Jogadas { get; set; } = new();
    public string InformacoesGerais { get; set; } = string.Empty;
    public string Tratamentos { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; }
    public DateTime AtualizadoEm { get; set; }

    public static ProntuarioLiturgicoDto FromEntity(ProntuarioLiturgico entity)
    {
        var jogadasNormalizadas = ProntuarioLiturgico.NormalizarJogadas(entity.Jogadas);

        return new ProntuarioLiturgicoDto
        {
            Id = entity.Id,
            LeadId = entity.LeadId,
            LeadNome = !string.IsNullOrWhiteSpace(entity.LeadNome) ? entity.LeadNome : entity.Lead?.Nome,
            DataRegistro = entity.DataRegistro.ToString("yyyy-MM-dd"),
            Sacerdote = ProntuarioLiturgico.NormalizarSacerdote(entity.Sacerdote),
            Jogadas = jogadasNormalizadas.Select(j => new ProntuarioJogadaDto
            {
                Numero = j.Numero,
                Odu = j.Odu,
                Polaridade = j.Polaridade,
                Observacao = j.Observacao,
                Pergunta = j.Pergunta
            }).ToList(),
            InformacoesGerais = entity.InformacoesGerais ?? string.Empty,
            Tratamentos = entity.Tratamentos ?? string.Empty,
            CriadoEm = entity.CriadoEm,
            AtualizadoEm = entity.AtualizadoEm
        };
    }
}
