namespace ERP.Buisness.Models.DTO.PurchaseDTOs
{
    public class CreatePurchaseOrderDTO
    {
        public int SupplierId { get; set; }
        public List<CreatePurchaseOrderItemDTO> Items { get; set; } = new List<CreatePurchaseOrderItemDTO>();
    }
}
