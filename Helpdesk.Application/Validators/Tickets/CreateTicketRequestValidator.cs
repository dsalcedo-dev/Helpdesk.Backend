using FluentValidation;
using Helpdesk.Application.DTOs.Tickets;

namespace Helpdesk.Application.Validators.Tickets;

public class CreateTicketRequestValidator : AbstractValidator<CreateTicketRequest>
{
    public CreateTicketRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.Priority)
            .InclusiveBetween(1, 3)
            .WithMessage("Priority must be between 1 (Low) and 3 (High)");
    }
}
