using BookStore.API.Contracts;
using BookStore.Core.Models;
using FluentValidation;

namespace BookStore.API.Validators;

public class BooksRequestValidator : AbstractValidator<BooksRequest>
{
    public BooksRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(Book.MaxTitleLength);

        RuleFor(x => x.Description)
            .MaximumLength(500);

        RuleFor(x => x.Price)
            .GreaterThan(0);
    }
}
