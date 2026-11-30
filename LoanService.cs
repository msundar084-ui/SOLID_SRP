namespace SOLID_SRP;

public sealed class LoanService
{
    private readonly Library library;
    private readonly List<Loan> loans = [];

    public LoanService(Library library)
    {
        ArgumentNullException.ThrowIfNull(library);
        this.library = library;
    }

    public IReadOnlyCollection<Loan> Loans => loans.AsReadOnly();

    public Loan LoanBook(string bookTitle, string memberName)
    {
        var book = library.FindBook(bookTitle);
        var member = library.FindMember(memberName);
        var loan = new Loan(book, member);
        loans.Add(loan);
        return loan;
    }
}
