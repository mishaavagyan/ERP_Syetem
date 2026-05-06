using ERP.Buisness.Models.DTO.SupplierDTOs;
using ERP.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Buisness.Models.DTO.PurchaseDTOs
{
    public class PurchaseOrderDTO
    {
        public int Id { get; set; }

        public int SupplierId { get; set; }

        public DateTime? OrderDate { get; set; }

        public int Status { get; set; }

        public decimal TotalAmount { get; set; }

        public virtual ICollection<PurchaseOrderItemDTO> PurchaseOrderItems { get; set; } = new List<PurchaseOrderItemDTO>();

        public virtual SupplierDTO Supplier { get; set; } = null!;
    }
}
