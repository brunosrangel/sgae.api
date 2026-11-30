using Microsoft.Extensions.Logging;
using Sgae.Application.Abstractions;
using Sgae.Application.Common.CQRS;
using Sgae.Application.Prontuarios.Commands.CreateProntuario;
using Sgae.Application.Prontuarios.DTOs;
using Sgae.Domain.Entities;
using Sgae.Domain.Exceptions;
using Sgae.Domain.Repositories;

namespace Sgae.Application.Prontuarios.Commands.UpdateProntuario;

public class UpdateProntuarioCommandHandler : ICommandHandler<UpdateProntuarioCommand, ProntuarioLiturgicoDto>
{
    private readonly IProntuarioLiturgicoRepository _prontuarioRepository;
    private readonly ILeadRepository _leadRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UpdateProntuarioCommandHandler> _logger;

    public UpdateProntuarioCommandHandler(
        IProntuarioLiturgicoRepository prontuarioRepository,
        ILeadRepository leadRepository,
        IUnitOfWork unitOfWork,
        ILogger<UpdateProntuarioCommandHandler> logger)
    {
        _prontuarioRepository = prontuarioRepository ?? throw new ArgumentNullException(nameof(prontuarioRepository));
        _leadRepository = leadRepository ?? throw new ArgumentNullException(nameof(leadRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ProntuarioLiturgicoDto> Handle(UpdateProntuarioCommand request, CancellationToken cancellationToken)
    {
        var prontuario = await _prontuarioRepository.GetByIdAsync(request.Id, cancellationToken);
        if (prontuario == null)
        {
            throw new NotFoundException($"Prontuário Litúrgico com ID '{request.Id}' não foi encontrado.");
        }

        string? leadNomeResolvido = request.LeadNome;

        if (request.LeadId.HasValue && request.LeadId.Value != Guid.Empty && request.LeadId.Value != prontuario.LeadId)
        {
            var novoLead = await _leadRepository.GetByIdAsync(request.LeadId.Value, cancellationToken);
            if (novoLead == null)
            {
                throw new NotFoundException($"Consulente (Lead) com ID '{request.LeadId.Value}' não foi encontrado.");
            }

            leadNomeResolvido = !string.IsNullOrWhiteSpace(request.LeadNome) ? request.LeadNome.Trim() : novoLead.Nome;
            prontuario.AlterarLead(novoLead.Id, leadNomeResolvido);
        }
        else if (string.IsNullOrWhiteSpace(leadNomeResolvido) && string.IsNullOrWhiteSpace(prontuario.LeadNome))
        {
            leadNomeResolvido = prontuario.Lead?.Nome;
        }

        var dataRegistro = ProntuarioLiturgico.ParseDataRegistro(request.DataRegistro);
        var jogadasEntrada = CreateProntuarioCommandHandler.MapJogadasInput(request.Jogadas);

        prontuario.Atualizar(
            leadNome: leadNomeResolvido,
            dataRegistro: dataRegistro,
            sacerdote: request.Sacerdote,
            jogadas: jogadasEntrada,
            informacoesGerais: request.InformacoesGerais,
            tratamentos: request.Tratamentos);

        _prontuarioRepository.Update(prontuario);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Prontuário Litúrgico atualizado com sucesso. ProntuarioId={ProntuarioId}, LeadId={LeadId}, DataRegistro={DataRegistro}",
            prontuario.Id,
            prontuario.LeadId,
            prontuario.DataRegistro);

        return ProntuarioLiturgicoDto.FromEntity(prontuario);
    }
}
