using Sgae.Domain.Entities;
using Sgae.Domain.Exceptions;
using Xunit;

namespace Sgae.Domain.Tests.Entities;

public class ProntuarioLiturgicoTests
{
    [Fact]
    public void CriarProntuario_ComCamposNulos_DeveAplicarPadroesENormalizar8Jogadas()
    {
        var leadId = Guid.NewGuid();
        var hojeUtc = DateOnly.FromDateTime(DateTime.UtcNow);

        var prontuario = new ProntuarioLiturgico(
            leadId: leadId,
            leadNome: null,
            dataRegistro: null,
            sacerdote: "   ",
            jogadas: null,
            informacoesGerais: null,
            tratamentos: null);

        Assert.Equal(leadId, prontuario.LeadId);
        Assert.Equal(ProntuarioLiturgico.SacerdotePadrao, prontuario.Sacerdote);
        Assert.Equal(hojeUtc, prontuario.DataRegistro);
        Assert.Equal(8, prontuario.Jogadas.Count);

        for (var i = 0; i < 8; i++)
        {
            Assert.Equal(i + 1, prontuario.Jogadas[i].Numero);
            Assert.Equal(string.Empty, prontuario.Jogadas[i].Odu);
            Assert.Equal(string.Empty, prontuario.Jogadas[i].Polaridade);
            Assert.Equal(string.Empty, prontuario.Jogadas[i].Observacao);
            Assert.Equal(string.Empty, prontuario.Jogadas[i].Pergunta);
        }

        Assert.Equal(string.Empty, prontuario.InformacoesGerais);
        Assert.Equal(string.Empty, prontuario.Tratamentos);
        Assert.Equal(prontuario.CriadoEm, prontuario.AtualizadoEm);
    }

    [Fact]
    public void CriarProntuario_ComJogadasParciaisEDesordenadas_DeveOrdenarDe1A8EPreencherFaltantes()
    {
        var leadId = Guid.NewGuid();
        var jogadasEntrada = new List<ProntuarioJogada>
        {
            new(5, "5 - Oxe", "Ibi", "Obs 5", "Perg 5"),
            new(1, "1 - Okaran", "Ire", "Obs 1", "Perg 1")
        };

        var prontuario = new ProntuarioLiturgico(
            leadId: leadId,
            leadNome: "Maria da Silva",
            dataRegistro: new DateOnly(2026, 11, 30),
            sacerdote: "Sidnei Nogueira",
            jogadas: jogadasEntrada,
            informacoesGerais: "Consulta anual",
            tratamentos: "Banho de ervas");

        Assert.Equal(8, prontuario.Jogadas.Count);
        Assert.Equal(1, prontuario.Jogadas[0].Numero);
        Assert.Equal("1 - Okaran", prontuario.Jogadas[0].Odu);
        Assert.Equal("Ire", prontuario.Jogadas[0].Polaridade);

        Assert.Equal(2, prontuario.Jogadas[1].Numero);
        Assert.Equal(string.Empty, prontuario.Jogadas[1].Odu);

        Assert.Equal(5, prontuario.Jogadas[4].Numero);
        Assert.Equal("5 - Oxe", prontuario.Jogadas[4].Odu);
        Assert.Equal("Ibi", prontuario.Jogadas[4].Polaridade);

        Assert.Equal(8, prontuario.Jogadas[7].Numero);
        Assert.Equal(string.Empty, prontuario.Jogadas[7].Polaridade);
    }

    [Theory]
    [InlineData("Positivo")]
    [InlineData("Negativo")]
    [InlineData("ire")]
    [InlineData("ibi")]
    public void CriarJogada_ComPolaridadeInvalida_DeveLancarDomainException(string polaridadeInvalida)
    {
        Assert.Throws<DomainException>(() =>
            new ProntuarioJogada(1, "1 - Okaran", polaridadeInvalida, "Obs", "Perg"));
    }

    [Fact]
    public void CriarProntuario_ComLeadIdVazio_DeveLancarDomainException()
    {
        Assert.Throws<DomainException>(() => new ProntuarioLiturgico(Guid.Empty));
    }

    [Fact]
    public void ParseDataRegistro_ComFormatoValidoEVazio_DeveRetornarDateOnlyCorreto()
    {
        var data = ProntuarioLiturgico.ParseDataRegistro("2026-11-30");
        Assert.Equal(new DateOnly(2026, 11, 30), data);

        var hoje = ProntuarioLiturgico.ParseDataRegistro("");
        Assert.Equal(DateOnly.FromDateTime(DateTime.UtcNow), hoje);

        Assert.Throws<DomainException>(() => ProntuarioLiturgico.ParseDataRegistro("30/11/2026-invalido"));
    }
}
