using System;
using System.Collections.Generic;

namespace BookManagerLibrary.Entities;

public partial class Loan
{
    public int LoanId { get; set; }

    public int? BookId { get; set; }

    public int? CustomerId { get; set; }

    public int? EmployeeId { get; set; }

    public DateTime? BorrowDate { get; set; }

    public DateTime DueDate { get; set; }

    public DateTime? ReturnDate { get; set; }

    public string? Status { get; set; }

    public virtual Book? Book { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual User? Employee { get; set; }
}
