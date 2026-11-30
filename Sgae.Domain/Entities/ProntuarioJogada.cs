using System.Text.Json.Serialization;
using Sgae.Domain.Exceptions;

namespace Sgae.Domain.Entities;

/// <summary>
/// Representa uma jogada individual (1 a 8) dentro do Prontuário Litúrgico de Merindilogun.
/// </summary>
public class ProntuarioJogada : IEquatable<ProntuarioJogada>
{
    public static readonly IReadOnlySet<string> PolaridadesPermitidas =
        new HashSet<string>(StringComparer.Ordinal) { string.Empty, "Ibi", "Ire" };

    public ProntuarioJogada()
    {
    }

    public ProntuarioJogada(
        int numero,
        string? odu = null,
        string? polaridade = null,
        string? observacao = null,
        string? pergunta = null)
    {
        if (numero < 1 || numero > ProntuarioLiturgico.TotalJogadas)
        {
            throw new DomainException($"O número da jogada deve estar entre 1 e {ProntuarioLiturgico.TotalJogadas}.");
        }

        Numero = numero;
        Odu = (odu ?? string.Empty).Trim();
        Polaridade = ValidarENormalizarPolaridade(polaridade, numero);
        Observacao = (observacao ?? string.Empty).Trim();
        Pergunta = (pergunta ?? string.Empty).Trim();
    }

    [JsonPropertyName("numero")]
    public int Numero { get; set; }

    [JsonPropertyName("odu")]
    public string Odu { get; set; } = string.Empty;

    [JsonPropertyName("polaridade")]
    public string Polaridade { get; set; } = string.Empty;

    [JsonPropertyName("observacao")]
    public string Observacao { get; set; } = string.Empty;

    [JsonPropertyName("pergunta")]
    public string Pergunta { get; set; } = string.Empty;

    public static string ValidarENormalizarPolaridade(string? polaridade, int numeroJogada)
    {
        var valor = (polaridade ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(valor))
        {
            return string.Empty;
        }

        if (PolaridadesPermitidas.Contains(valor))
        {
            return valor;
        }

        throw new DomainException(
            $"Polaridade inválida na jogada {numeroJogada}: '{valor}'. Valores permitidos: 'Ibi', 'Ire' ou ''.");
    }

    public bool Equals(ProntuarioJogada? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;

        return Numero == other.Numero
            && string.Equals(Odu, other.Odu, StringComparison.Ordinal)
            && string.Equals(Polaridade, other.Polaridade, StringComparison.Ordinal)
            && string.Equals(Observacao, other.Observacao, StringComparison.Ordinal)
            && string.Equals(Pergunta, other.Pergunta, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj) => Equals(obj as ProntuarioJogada);

    public override int GetHashCode() =>
        HashCode.Combine(Numero, Odu, Polaridade, Observacao, Pergunta);
}
