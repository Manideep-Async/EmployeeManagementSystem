using EmployeeManagement.Core.DTOs;
using FluentValidation;

namespace EmployeeManagement.API.Validators
{
    public class CreateDepartmentValidator : AbstractValidator<CreateDepartmentRequest>
    {
        public CreateDepartmentValidator()
        {
            RuleFor(x => x.DepartmentName)
                .NotEmpty()
                .WithMessage("Department name required");
        }
    }
}
