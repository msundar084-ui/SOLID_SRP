using SOLID_SRP;

var library = new Library();
library.AddMember(new Member("Sundar"));
library.AddBook(new Book("C# in Depth"));

var loanService = new LoanService(library);
loanService.LoanBook("C# in Depth", "Sundar");

var reportService = new ReportService();
Console.WriteLine(reportService.GenerateReport(loanService.Loans));
