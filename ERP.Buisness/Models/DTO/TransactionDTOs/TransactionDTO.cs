using ERP.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Buisness.Models.DTO.TransactionDTOs
{
    public class TransactionDTO
    {
        public int Id { get; set; }

        public int? PurchaseOrderId { get; set; }

        public decimal Amount { get; set; }

        public int Type { get; set; }

        public int? CompanyAccountId { get; set; }

        public DateTime? TransactionTime { get; set; }

        public string Description { get; set; } = null!;
    }
}
