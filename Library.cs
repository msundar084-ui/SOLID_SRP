namespace SOLID_SRP;

public sealed class Library
{
    private readonly Dictionary<string, Book> books = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Member> members = new(StringComparer.OrdinalIgnoreCase);

    public void AddBook(Book book)
    {
        ArgumentNullException.ThrowIfNull(book);
        if (!books.TryAdd(book.Title, book))
        {
            throw new InvalidOperationException($"A book titled '{book.Title}' is already registered.");
        }
    }

    public void AddMember(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);
        if (!members.TryAdd(member.Name, member))
        {
            throw new InvalidOperationException($"A member named '{member.Name}' is already registered.");
        }
    }

    public Book FindBook(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        return books.TryGetValue(title, out var book)
            ? book
            : throw new KeyNotFoundException($"Book '{title}' is not registered.");
    }

    public Member FindMember(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return members.TryGetValue(name, out var member)
            ? member
            : throw new KeyNotFoundException($"Member '{name}' is not registered.");
    }
}
