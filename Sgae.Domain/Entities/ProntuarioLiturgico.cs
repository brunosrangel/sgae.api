using System.Globalization;
using Sgae.Domain.Common;
using Sgae.Domain.Exceptions;

namespace Sgae.Domain.Entities;

/// <summary>
/// Entidade representando o Prontuário Litúrgico de 8 Jogadas vinculado a um Consulente (Lead).
/// Suporta múltiplos prontuários por consulente (histórico por data — relação 1:N).
/// </summary>
public class ProntuarioLiturgico : BaseEntity
{
    public const string SacerdotePadrao = "Sidnei Nogueira";
    public const int TotalJogadas = 8;

    private ProntuarioLiturgico()
    {
        Jogadas = CriarJogadasVazias();
    }

    public ProntuarioLiturgico(
        Guid leadId,
        string? leadNome = null,
        DateOnly? dataRegistro = null,
        string? sacerdote = null,
        IEnumerable<ProntuarioJogada>? jogadas = null,
        string? informacoesGerais = null,
        string? tratamentos = null)
    {
        if (leadId == Guid.Empty)
        {
            throw new DomainException("O prontuário litúrgico deve estar vinculado a um Consulente (LeadId) válido.");
        }

        LeadId = leadId;
        LeadNome = string.IsNullOrWhiteSpace(leadNome) ? null : leadNome.Trim();
        DataRegistro = dataRegistro ?? DateOnly.FromDateTime(DateTime.UtcNow);
        Sacerdote = NormalizarSacerdote(sacerdote);
        Jogadas = NormalizarJogadas(jogadas);
        InformacoesGerais = (informacoesGerais ?? string.Empty).Trim();
        Tratamentos = (tratamentos ?? string.Empty).Trim();

        CriadoEm = CreatedAt;
        AtualizadoEm = CreatedAt;
    }

    public Guid LeadId { get; private set; }
    public virtual Lead Lead { get; private set; } = null!;

    public string? LeadNome { get; private set; }
    public DateOnly DataRegistro { get; private set; }
    public string Sacerdote { get; private set; } = SacerdotePadrao;
    public List<ProntuarioJogada> Jogadas { get; private set; } = CriarJogadasVazias();
    public string InformacoesGerais { get; private set; } = string.Empty;
    public string Tratamentos { get; private set; } = string.Empty;
    public DateTime CriadoEm { get; private set; }
    public DateTime AtualizadoEm { get; private set; }

    public void Atualizar(
        string? leadNome,
        DateOnly? dataRegistro,
        string? sacerdote,
        IEnumerable<ProntuarioJogada>? jogadas,
        string? informacoesGerais,
        string? tratamentos)
    {
        if (leadNome != null)
        {
            LeadNome = string.IsNullOrWhiteSpace(leadNome) ? null : leadNome.Trim();
        }

        DataRegistro = dataRegistro ?? DateOnly.FromDateTime(DateTime.UtcNow);
        Sacerdote = NormalizarSacerdote(sacerdote);
        Jogadas = NormalizarJogadas(jogadas);
        InformacoesGerais = (informacoesGerais ?? string.Empty).Trim();
        Tratamentos = (tratamentos ?? string.Empty).Trim();

        RegisterUpdate();
        AtualizadoEm = UpdatedAt ?? DateTime.UtcNow;
    }

    public void AlterarLead(Guid leadId, string? leadNome)
    {
        if (leadId == Guid.Empty)
        {
            throw new DomainException("O Consulente (LeadId) informado é inválido.");
        }

        LeadId = leadId;
        if (!string.IsNullOrWhiteSpace(leadNome))
        {
            LeadNome = leadNome.Trim();
        }

        RegisterUpdate();
        AtualizadoEm = UpdatedAt ?? DateTime.UtcNow;
    }

    public static string NormalizarSacerdote(string? sacerdote)
    {
        return string.IsNullOrWhiteSpace(sacerdote) ? SacerdotePadrao : sacerdote.Trim();
    }

    public static DateOnly ParseDataRegistro(string? dataRegistro)
    {
        if (string.IsNullOrWhiteSpace(dataRegistro))
        {
            return DateOnly.FromDateTime(DateTime.UtcNow);
        }

        var trimmed = dataRegistro.Trim();

        if (DateOnly.TryParseExact(trimmed, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var exactDate))
        {
            return exactDate;
        }

        if (DateTimeOffset.TryParse(trimmed, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsedDateTime))
        {
            return DateOnly.FromDateTime(parsedDateTime.UtcDateTime);
        }

        throw new DomainException($"Data de registro inválida: '{dataRegistro}'. Utilize o formato YYYY-MM-DD.");
    }

    public static List<ProntuarioJogada> CriarJogadasVazias()
    {
        var lista = new List<ProntuarioJogada>(TotalJogadas);
        for (var i = 1; i <= TotalJogadas; i++)
        {
            lista.Add(new ProntuarioJogada(i, string.Empty, string.Empty, string.Empty, string.Empty));
        }

        return lista;
    }

    public static List<ProntuarioJogada> NormalizarJogadas(IEnumerable<ProntuarioJogada>? jogadas)
    {
        var slots = new Dictionary<int, ProntuarioJogada>(TotalJogadas);

        if (jogadas != null)
        {
            var listaEntrada = jogadas.ToList();
            if (listaEntrada.Count > TotalJogadas)
            {
                throw new DomainException($"O prontuário litúrgico aceita no máximo {TotalJogadas} jogadas.");
            }

            var index = 1;
            foreach (var item in listaEntrada)
            {
                if (item == null)
                {
                    index++;
                    continue;
                }

                var numero = item.Numero == 0 ? index : item.Numero;
                if (numero < 1 || numero > TotalJogadas)
                {
                    throw new DomainException($"Número de jogada inválido: {item.Numero}. Os números permitidos são de 1 a {TotalJogadas}.");
                }

                slots[numero] = new ProntuarioJogada(
                    numero,
                    item.Odu,
                    item.Polaridade,
                    item.Observacao,
                    item.Pergunta);

                index++;
            }
        }

        var normalizadas = new List<ProntuarioJogada>(TotalJogadas);
        for (var i = 1; i <= TotalJogadas; i++)
        {
            if (slots.TryGetValue(i, out var jogada))
            {
                normalizadas.Add(jogada);
            }
            else
            {
                normalizadas.Add(new ProntuarioJogada(i, string.Empty, string.Empty, string.Empty, string.Empty));
            }
        }

        return normalizadas;
    }
}
