namespace SOLID_SRP;

public sealed class Loan
{
    public Loan(Book book, Member member)
    {
        ArgumentNullException.ThrowIfNull(book);
        ArgumentNullException.ThrowIfNull(member);
        Book = book;
        Member = member;
    }

    public Book Book { get; }

    public Member Member { get; }
}
