using System;
using System.Collections.Generic;

namespace ERP.Data.Models;

public partial class CompanyAccount
{
    public int Id { get; set; }

    public string? AccountName { get; set; }

    public decimal Balance { get; set; }

    public string? Currency { get; set; }

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
