using Microsoft.Extensions.Logging;
using Sgae.Application.Abstractions;
using Sgae.Application.Common.CQRS;
using Sgae.Domain.Exceptions;
using Sgae.Domain.Repositories;

namespace Sgae.Application.Prontuarios.Commands.DeleteProntuario;

public class DeleteProntuarioCommandHandler : ICommandHandler<DeleteProntuarioCommand>
{
    private readonly IProntuarioLiturgicoRepository _prontuarioRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DeleteProntuarioCommandHandler> _logger;

    public DeleteProntuarioCommandHandler(
        IProntuarioLiturgicoRepository prontuarioRepository,
        IUnitOfWork unitOfWork,
        ILogger<DeleteProntuarioCommandHandler> logger)
    {
        _prontuarioRepository = prontuarioRepository ?? throw new ArgumentNullException(nameof(prontuarioRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Handle(DeleteProntuarioCommand request, CancellationToken cancellationToken)
    {
        var prontuario = await _prontuarioRepository.GetByIdAsync(request.Id, cancellationToken);
        if (prontuario == null)
        {
            throw new NotFoundException($"Prontuário Litúrgico com ID '{request.Id}' não foi encontrado.");
        }

        _prontuarioRepository.Delete(prontuario);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Prontuário Litúrgico excluído com sucesso. ProntuarioId={ProntuarioId}, LeadId={LeadId}",
            prontuario.Id,
            prontuario.LeadId);
    }
}
