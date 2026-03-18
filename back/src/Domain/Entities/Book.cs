using FluentValidation;
using System.Text.Json.Serialization;


namespace Domain.Entities;

public class Book : Entity<Book>
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string Description { get; set; }

    protected Book() { }

    public Book(string title, string author, string description)
    {
        Title = title;
        Author = author;
        Description = description;

        SetLastAction();
        IsValid();
    }

    public override bool IsValid()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .Length(10, 100);

        RuleFor(x => x.Author)
            .NotEmpty()
            .Length(10, 100);

        RuleFor(x => x.Description)
            .MaximumLength(1024);

        ValidationResult = Validate(this);
        return ValidationResult.IsValid;
    }

}