using Microsoft.Extensions.Logging;
using Sgae.Application.Abstractions;
using Sgae.Application.Common.CQRS;
using Sgae.Application.Prontuarios.DTOs;
using Sgae.Domain.Entities;
using Sgae.Domain.Exceptions;
using Sgae.Domain.Repositories;

namespace Sgae.Application.Prontuarios.Commands.CreateProntuario;

public class CreateProntuarioCommandHandler : ICommandHandler<CreateProntuarioCommand, ProntuarioLiturgicoDto>
{
    private readonly IProntuarioLiturgicoRepository _prontuarioRepository;
    private readonly ILeadRepository _leadRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateProntuarioCommandHandler> _logger;

    public CreateProntuarioCommandHandler(
        IProntuarioLiturgicoRepository prontuarioRepository,
        ILeadRepository leadRepository,
        IUnitOfWork unitOfWork,
        ILogger<CreateProntuarioCommandHandler> logger)
    {
        _prontuarioRepository = prontuarioRepository ?? throw new ArgumentNullException(nameof(prontuarioRepository));
        _leadRepository = leadRepository ?? throw new ArgumentNullException(nameof(leadRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ProntuarioLiturgicoDto> Handle(CreateProntuarioCommand request, CancellationToken cancellationToken)
    {
        if (request.LeadId == Guid.Empty)
        {
            throw new DomainException("O identificador do consulente (leadId) é obrigatório.");
        }

        var lead = await _leadRepository.GetByIdAsync(request.LeadId, cancellationToken);
        if (lead == null)
        {
            throw new NotFoundException($"Consulente (Lead) com ID '{request.LeadId}' não foi encontrado.");
        }

        var dataRegistro = ProntuarioLiturgico.ParseDataRegistro(request.DataRegistro);
        var leadNome = !string.IsNullOrWhiteSpace(request.LeadNome) ? request.LeadNome.Trim() : lead.Nome;

        var jogadasEntrada = MapJogadasInput(request.Jogadas);

        var prontuario = new ProntuarioLiturgico(
            leadId: request.LeadId,
            leadNome: leadNome,
            dataRegistro: dataRegistro,
            sacerdote: request.Sacerdote,
            jogadas: jogadasEntrada,
            informacoesGerais: request.InformacoesGerais,
            tratamentos: request.Tratamentos);

        await _prontuarioRepository.AddAsync(prontuario, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Prontuário Litúrgico criado com sucesso. ProntuarioId={ProntuarioId}, LeadId={LeadId}, DataRegistro={DataRegistro}",
            prontuario.Id,
            prontuario.LeadId,
            prontuario.DataRegistro);

        return ProntuarioLiturgicoDto.FromEntity(prontuario);
    }

    internal static List<ProntuarioJogada>? MapJogadasInput(List<ProntuarioJogadaInputDto>? input)
    {
        if (input == null)
        {
            return null;
        }

        if (input.Count > ProntuarioLiturgico.TotalJogadas)
        {
            throw new DomainException($"O prontuário litúrgico aceita no máximo {ProntuarioLiturgico.TotalJogadas} jogadas.");
        }

        var result = new List<ProntuarioJogada>(input.Count);
        for (var i = 0; i < input.Count; i++)
        {
            var item = input[i];
            if (item == null) continue;

            var numero = item.Numero == 0 ? i + 1 : item.Numero;
            result.Add(new ProntuarioJogada(
                numero: numero,
                odu: item.Odu,
                polaridade: item.Polaridade,
                observacao: item.Observacao,
                pergunta: item.Pergunta));
        }

        return result;
    }
}
