using ERP.Buisness.Models.DTO.PurchaseDTOs;
using ERP.Data.Models;

namespace ERP.Buisness.Models.DTO.SupplierDTOs
{
    public class SupplierDTO
    {
        public string Name { get; set; } = null!;

        public string? Email { get; set; }

        public string? Phone { get; set; }
        public ICollection<PurchaseOrderDTO> PurchaseOrders { get; set; } = new List<PurchaseOrderDTO>();
    }
}

