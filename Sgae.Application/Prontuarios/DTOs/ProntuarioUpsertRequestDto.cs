namespace Sgae.Application.Prontuarios.DTOs;

/// <summary>
/// Payload de entrada para criação ou atualização de um Prontuário Litúrgico de 8 Jogadas.
/// </summary>
public class ProntuarioUpsertRequestDto
{
    public Guid LeadId { get; set; }
    public string? LeadNome { get; set; }
    public string? DataRegistro { get; set; }
    public string? Sacerdote { get; set; }
    public List<ProntuarioJogadaInputDto>? Jogadas { get; set; }
    public string? InformacoesGerais { get; set; }
    public string? Tratamentos { get; set; }
}

/// <summary>
/// Payload de entrada de uma jogada individual no Prontuário Litúrgico.
/// </summary>
public class ProntuarioJogadaInputDto
{
    public int Numero { get; set; }
    public string? Odu { get; set; }
    public string? Polaridade { get; set; }
    public string? Observacao { get; set; }
    public string? Pergunta { get; set; }
}
