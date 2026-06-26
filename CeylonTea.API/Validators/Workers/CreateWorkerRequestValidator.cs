using CeylonTea.API.Models.DTOs.Worker;
using CeylonTea.API.Models.Enums;
using FluentValidation;

namespace CeylonTea.API.Validators;

public class CreateWorkerRequestValidator : AbstractValidator<CreateWorkerRequest>
{
    public CreateWorkerRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.");

        RuleFor(x => x.Nic)
            .NotEmpty().WithMessage("NIC is required.")
            .MaximumLength(12).WithMessage("NIC cannot exceed 12 characters.");

        RuleFor(x => x.ContactNumber)
            .NotEmpty().WithMessage("Contact number is required.")
            .MaximumLength(15).WithMessage("Contact number cannot exceed 15 characters.");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address is required.")
            .MaximumLength(250).WithMessage("Address cannot exceed 250 characters.");

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("Invalid gender value.");

        RuleFor(x => x.JobType)
            .IsInEnum().WithMessage("Invalid job type value.");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty().WithMessage("Date of birth is required.")
            .LessThan(DateTime.UtcNow.AddYears(-18))
            .WithMessage("Worker must be at least 18 years old.");

        RuleFor(x => x.JoinedDate)
            .NotEmpty().WithMessage("Joined date is required.")
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("Joined date cannot be in the future.");
    }
}