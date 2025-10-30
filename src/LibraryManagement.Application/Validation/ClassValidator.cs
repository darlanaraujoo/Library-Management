using FluentValidation;
using LibraryManagement.Application.DTOs;

namespace LibraryManagement.Application.Validation;

public class ClassValidator : AbstractValidator<ClassDto>
{
    public ClassValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);
    }
}


