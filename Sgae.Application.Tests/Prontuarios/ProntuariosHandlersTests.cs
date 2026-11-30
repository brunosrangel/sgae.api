using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Sgae.Application.Abstractions;
using Sgae.Application.Prontuarios.Commands.CreateProntuario;
using Sgae.Application.Prontuarios.Commands.DeleteProntuario;
using Sgae.Application.Prontuarios.Commands.UpdateProntuario;
using Sgae.Application.Prontuarios.DTOs;
using Sgae.Application.Prontuarios.Queries.GetAllProntuarios;
using Sgae.Application.Prontuarios.Queries.GetProntuarioById;
using Sgae.Application.Prontuarios.Queries.GetProntuariosByLeadId;
using Sgae.Domain.Entities;
using Sgae.Domain.Exceptions;
using Sgae.Infrastructure.Persistence;
using Sgae.Infrastructure.Persistence.Repositories;
using Xunit;

namespace Sgae.Application.Tests.Prontuarios;

public class ProntuariosHandlersTests
{
    private static AppDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"ProntuariosTests_{Guid.NewGuid()}")
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task FluxoCompletoCrudEOrdenacaoMultiplosProntuariosPorLead_DeveFuncionarCorretamente()
    {
        await using var context = CreateInMemoryContext();
        var leadRepo = new LeadRepository(context);
        var prontuarioRepo = new ProntuarioLiturgicoRepository(context);
        var uow = new UnitOfWork(context, Mock.Of<IDomainEventDispatcher>());

        var lead = new Lead("João Consulente", "11999998888", "joao@teste.com", "São Paulo", "SP");
        await leadRepo.AddAsync(lead);
        await uow.SaveChangesAsync();

        var createHandler = new CreateProntuarioCommandHandler(
            prontuarioRepo,
            leadRepo,
            uow,
            Mock.Of<ILogger<CreateProntuarioCommandHandler>>());

        // Criar 2 prontuários para o mesmo consulente em datas diferentes (relação 1:N)
        var primeiro = await createHandler.Handle(new CreateProntuarioCommand(
            LeadId: lead.Id,
            LeadNome: null,
            DataRegistro: "2026-10-15",
            Sacerdote: null,
            Jogadas: new List<ProntuarioJogadaInputDto>
            {
                new() { Numero = 1, Odu = "1 - Okaran", Polaridade = "Ire", Observacao = "Abertura", Pergunta = "Caminho?" }
            },
            InformacoesGerais: "Primeira consulta",
            Tratamentos: "Banho de folhas"), CancellationToken.None);

        var segundo = await createHandler.Handle(new CreateProntuarioCommand(
            LeadId: lead.Id,
            LeadNome: "João Consulente",
            DataRegistro: "2026-11-30",
            Sacerdote: "Sidnei Nogueira",
            Jogadas: new List<ProntuarioJogadaInputDto>
            {
                new() { Numero = 3, Odu = "3 - Etáogundá", Polaridade = "Ibi", Observacao = "Atenção", Pergunta = "Trabalho?" }
            },
            InformacoesGerais: "Segunda consulta",
            Tratamentos: "Ebó"), CancellationToken.None);

        Assert.Equal("João Consulente", primeiro.LeadNome);
        Assert.Equal("Sidnei Nogueira", primeiro.Sacerdote);
        Assert.Equal(8, primeiro.Jogadas.Count);
        Assert.Equal(8, segundo.Jogadas.Count);

        // Listar por Lead -> deve ordenar por DataRegistro DESC
        var getByLeadHandler = new GetProntuariosByLeadIdQueryHandler(prontuarioRepo);
        var listaLead = await getByLeadHandler.Handle(new GetProntuariosByLeadIdQuery(lead.Id), CancellationToken.None);

        Assert.Equal(2, listaLead.Count);
        Assert.Equal("2026-11-30", listaLead[0].DataRegistro);
        Assert.Equal("2026-10-15", listaLead[1].DataRegistro);

        // Lead sem registros -> retorna lista vazia
        var listaVazia = await getByLeadHandler.Handle(new GetProntuariosByLeadIdQuery(Guid.NewGuid()), CancellationToken.None);
        Assert.Empty(listaVazia);

        // Atualizar prontuário
        var updateHandler = new UpdateProntuarioCommandHandler(
            prontuarioRepo,
            leadRepo,
            uow,
            Mock.Of<ILogger<UpdateProntuarioCommandHandler>>());

        var atualizado = await updateHandler.Handle(new UpdateProntuarioCommand(
            Id: primeiro.Id,
            LeadId: null,
            LeadNome: null,
            DataRegistro: "2026-10-20",
            Sacerdote: "",
            Jogadas: new List<ProntuarioJogadaInputDto>
            {
                new() { Numero = 8, Odu = "8 - Ejionile", Polaridade = "Ire", Observacao = "Fechamento", Pergunta = "Saúde?" }
            },
            InformacoesGerais: "Atualizado",
            Tratamentos: "Bori"), CancellationToken.None);

        Assert.Equal("2026-10-20", atualizado.DataRegistro);
        Assert.Equal("Sidnei Nogueira", atualizado.Sacerdote);
        Assert.Equal("8 - Ejionile", atualizado.Jogadas[7].Odu);
        Assert.Equal("Ire", atualizado.Jogadas[7].Polaridade);

        // Buscar todos ordenados
        var getAllHandler = new GetAllProntuariosQueryHandler(prontuarioRepo);
        var todos = await getAllHandler.Handle(new GetAllProntuariosQuery(), CancellationToken.None);
        Assert.Equal(2, todos.Count);
        Assert.Equal(segundo.Id, todos[0].Id);

        // Excluir prontuário
        var deleteHandler = new DeleteProntuarioCommandHandler(
            prontuarioRepo,
            uow,
            Mock.Of<ILogger<DeleteProntuarioCommandHandler>>());

        await deleteHandler.Handle(new DeleteProntuarioCommand(primeiro.Id), CancellationToken.None);

        var getByIdHandler = new GetProntuarioByIdQueryHandler(prontuarioRepo);
        var aposDelete = await getByIdHandler.Handle(new GetProntuarioByIdQuery(primeiro.Id), CancellationToken.None);
        Assert.Null(aposDelete);

        // Excluir inexistente -> NotFoundException (404)
        await Assert.ThrowsAsync<NotFoundException>(() =>
            deleteHandler.Handle(new DeleteProntuarioCommand(Guid.NewGuid()), CancellationToken.None));
    }
}
