
using ContactManagement.BLL.DTOs;
using FluentValidation;

namespace ContactManagement.BLL.Validators
{
    public class PaginationValidator : AbstractValidator<PaginationDto>
    {
        public PaginationValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1);

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100);

            RuleFor(x => x.Search)
                .MaximumLength(100);

            RuleFor(x => x.City)
                .MaximumLength(100);

            RuleFor(x => x.SortBy)
                .Must(x => new[]
                {
                    "Id", "FirstName", "LastName", "Email", "CreatedAt"
                }.Contains(x, StringComparer.OrdinalIgnoreCase))
                .WithMessage("Invalid sorting column.");

            RuleFor(x => x.SortOrder)
                .Must(x =>
                    x.Equals("asc", StringComparison.OrdinalIgnoreCase) ||
                    x.Equals("desc", StringComparison.OrdinalIgnoreCase))
                .WithMessage("Sort order must be asc or desc.");
        }
    }
}
