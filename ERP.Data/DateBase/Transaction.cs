using System;
using System.Collections.Generic;

namespace ERP.Data.Models;

public partial class Transaction
{
    public int Id { get; set; }

    public int? PurchaseOrderId { get; set; }

    public decimal Amount { get; set; }

    public int Type { get; set; }

    public DateTime? TransactionTime { get; set; }

    public string Description { get; set; } = null!;

    public int? CompanyAccountId { get; set; }

    public virtual CompanyAccount? CompanyAccount { get; set; }

    public virtual PurchaseOrder? PurchaseOrder { get; set; }
}
