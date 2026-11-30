using Sgae.Application.Common.CQRS;

namespace Sgae.Application.Prontuarios.Commands.DeleteProntuario;

public record DeleteProntuarioCommand(Guid Id) : ICommand;
