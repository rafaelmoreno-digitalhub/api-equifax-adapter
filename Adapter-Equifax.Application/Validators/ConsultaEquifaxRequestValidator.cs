using Adapter_Equifax.Application.DTOs;
using FluentValidation;

namespace Adapter_Equifax.Application.Validators;

public sealed class ConsultaEquifaxRequestValidator : AbstractValidator<ConsultaEquifaxRequest>
{
    public ConsultaEquifaxRequestValidator()
    {
        RuleFor(x => x.documento)
            .NotEmpty().WithMessage("El documento es requerido.")
            .MaximumLength(20).WithMessage("El documento no puede exceder 20 caracteres.");

        RuleFor(x => x.tipodocumento)
            .NotEmpty().WithMessage("El tipo de documento es requerido.")
            .MaximumLength(10).WithMessage("El tipo de documento no puede exceder 10 caracteres.");
    }
}
