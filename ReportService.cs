using System.Text;

namespace SOLID_SRP;

public sealed class ReportService
{
    public string GenerateReport(IEnumerable<Loan> loans)
    {
        ArgumentNullException.ThrowIfNull(loans);

        var report = new StringBuilder("Library Report:");
        foreach (var loan in loans)
        {
            report.AppendLine();
            report.Append($"{loan.Member.Name} has {loan.Book.Title}");
        }

        return report.ToString();
    }
}
