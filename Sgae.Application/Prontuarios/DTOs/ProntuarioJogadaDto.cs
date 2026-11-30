namespace Sgae.Application.Prontuarios.DTOs;

/// <summary>
/// Representação JSON de uma jogada individual (1 a 8) do Prontuário Litúrgico.
/// </summary>
public class ProntuarioJogadaDto
{
    public int Numero { get; set; }
    public string Odu { get; set; } = string.Empty;
    public string Polaridade { get; set; } = string.Empty;
    public string Observacao { get; set; } = string.Empty;
    public string Pergunta { get; set; } = string.Empty;
}
