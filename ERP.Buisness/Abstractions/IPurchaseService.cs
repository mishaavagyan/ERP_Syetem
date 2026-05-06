using ERP.Buisness.Models.DTO.PurchaseDTOs;
using ERP.Buisness.Models.ResponseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Buisness.Abstractions
{
    public interface IPurchaseService
    {
        public Task<ResponseModelWithBody<IEnumerable<PurchaseOrderDTO>>> GetAllOrdersAsync();
        public Task<ResponseModelWithBody<PurchaseOrderDTO>> GetOrderByIdAsync(int id); 
        public Task<ResponseModel> CreateOrderAsync(CreatePurchaseOrderDTO purchaseOrder);
        public Task<ResponseModel> ApproveOrderAsync(int id,int accountId);
        public Task<ResponseModel> CancelOrderAsync(int id);
    }
}
