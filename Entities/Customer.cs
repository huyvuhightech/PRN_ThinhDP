using System;
using System.Collections.Generic;

namespace BookManagerLibrary.Entities;

public partial class Customer
{
    public int CustomerId { get; set; }

    public string Cccd { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public int BirthYear { get; set; }

    // Thêm 2 thuộc tính mới, cho phép null
    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
