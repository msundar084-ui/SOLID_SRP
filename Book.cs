namespace SOLID_SRP;

public sealed class Book
{
    public Book(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        Title = title;
    }

    public string Title { get; }
}
