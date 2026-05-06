using ERP.Buisness.Abstractions;
using ERP.Buisness.Models.DTO;
using ERP.Buisness.Models.DTO.PurchaseDTOs;
using ERP.Buisness.Models.DTO.SupplierDTOs;
using ERP.Buisness.Models.ResponseModels;
using ERP.Data.Abstractions;
using ERP.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Headers;

namespace ERP.Buisness.Implementations
{
    public class PurchaseService : IPurchaseService
    {
        private readonly IUnitOfWork _context;
        public PurchaseService(IUnitOfWork context)
        {
            _context = context;
        }
        public async Task<ResponseModel> CreateOrderAsync(CreatePurchaseOrderDTO purchaseDto)
        {
            var supplier = await _context.Supplier.GetAsync(x => x.Id == purchaseDto.SupplierId);
            if (supplier is null)
            {
                return new ResponseModel { Message = "Supplier Not Found", StatusCode = HttpStatusCode.NotFound };
            }
            if (purchaseDto.Items == null || !purchaseDto.Items.Any())
            {
                return new ResponseModel { Message = "Items Not Found", StatusCode = HttpStatusCode.NotFound };
            }
            PurchaseOrder purchaseOrder = new PurchaseOrder()
            {
                OrderDate = DateTime.Now,
                SupplierId = purchaseDto.SupplierId,
                Status = (int)OrderStatus.Pending,
                TotalAmount = 0,
            };
            decimal totalAmount = 0m;
            foreach (var item in purchaseDto.Items)
            {
                var product = await _context.Product.GetAsync(x => x.Id == item.ProductId);

                if (product is null)
                {
                    return new ResponseModel
                    {
                        Message = $"Product with Id {item.ProductId} not found",
                        StatusCode = HttpStatusCode.NotFound
                    };
                }

                decimal lineTotal = product.Price * item.Quantity;

                PurchaseOrderItem purchaseOrderItem = new PurchaseOrderItem()
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                    LineTotal = lineTotal
                };

                purchaseOrder.PurchaseOrderItems.Add(purchaseOrderItem);

                totalAmount += lineTotal;

            }
            purchaseOrder.TotalAmount = totalAmount;
            await _context.PurchaseOrder.AddAsync(purchaseOrder);
            await _context.SaveChangesAsync();
            return new ResponseModel { Message = "Created Successfully", StatusCode = HttpStatusCode.OK };

        }
        public async Task<ResponseModelWithBody<IEnumerable<PurchaseOrderDTO>>> GetAllOrdersAsync()
        {
            var purchaseOrders = _context.PurchaseOrder.GetAllAsQueryable();
            var result = await purchaseOrders.Take(100).Select(x => new PurchaseOrderDTO
            {
                Id = x.Id,
                OrderDate = x.OrderDate,
                Status = x.Status,
                SupplierId = x.SupplierId,
                TotalAmount = x.TotalAmount,
            }).ToListAsync();
            if (!result.Any())
            {
                return new ResponseModelWithBody<IEnumerable<PurchaseOrderDTO>> { Message = "Orders Not Found", StatusCode = HttpStatusCode.NotFound };
            }
            return new ResponseModelWithBody<IEnumerable<PurchaseOrderDTO>> { StatusCode = HttpStatusCode.OK, Body = result, Message = " Success" };
        }

        public async Task<ResponseModelWithBody<PurchaseOrderDTO>> GetOrderByIdAsync(int id)
        {
            var purchaseOrder = await _context.PurchaseOrder.GetAsync(x => x.Id == id, x => x.Include(x => x.PurchaseOrderItems).Include(x => x.Supplier));
            if (purchaseOrder is null)
            {
                return new ResponseModelWithBody<PurchaseOrderDTO> { Message = "Product Not Found", StatusCode = HttpStatusCode.NotFound };
            }
            PurchaseOrderDTO purchaseOrderDTO = new PurchaseOrderDTO
            {
                Id = purchaseOrder.Id,
                OrderDate = purchaseOrder.OrderDate,
                Status = purchaseOrder.Status,
                SupplierId = purchaseOrder.SupplierId,
                TotalAmount = purchaseOrder.TotalAmount,
                Supplier = new SupplierDTO { Email = purchaseOrder.Supplier.Email, Name = purchaseOrder.Supplier.Name, Phone = purchaseOrder.Supplier.Phone },
            };
            List<PurchaseOrderItemDTO> purchaseOrderItemDTO = new List<PurchaseOrderItemDTO>();
            foreach (var item in purchaseOrder.PurchaseOrderItems)
            {
                PurchaseOrderItemDTO dto = new PurchaseOrderItemDTO
                {
                    Id = item.Id,
                    LineTotal = item.LineTotal,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    ProductId = item.ProductId,
                };
                purchaseOrderItemDTO.Add(dto);
            }
            purchaseOrderDTO.PurchaseOrderItems = purchaseOrderItemDTO;
            return new ResponseModelWithBody<PurchaseOrderDTO> { Body = purchaseOrderDTO, Message = "Success", StatusCode = HttpStatusCode.OK };
        }
       
        public async Task<ResponseModel> CancelOrderAsync(int id)
        {
            var order = await _context.PurchaseOrder.GetAsync(x=>x.Id == id);
            if (order is null)
                return new ResponseModel { Message = "Order Not Found", StatusCode = HttpStatusCode.NotFound };
            if (order.Status == (int)OrderStatus.Cancelled)
                return new ResponseModel { Message = "Order is Cancelled", StatusCode = HttpStatusCode.BadRequest }; 
            if (order.Status == (int)OrderStatus.Approved)
                return new ResponseModel { Message = "Order is Approved Cannot Cancel", StatusCode = HttpStatusCode.BadRequest };

            order.Status = (int)OrderStatus.Cancelled;
            _context.PurchaseOrder.Update(order);
            await _context.SaveChangesAsync();
            return new ResponseModel { Message = "Order Cancelled Successfully",StatusCode = HttpStatusCode.OK };
        }
        public async Task<ResponseModel> ApproveOrderAsync(int id, int accountId)
        {
            var order = await _context.PurchaseOrder.GetAsync(x => x.Id == id,x=>x.Include(x=>x.PurchaseOrderItems));
            var account = await _context.CompanyAccount.GetAsync(x => x.Id == accountId);
            if (order is null)
                return new ResponseModel { Message = "Order Not Found", StatusCode = HttpStatusCode.NotFound };
            if (account is null)
                return new ResponseModel { Message = "Account Not Found", StatusCode = HttpStatusCode.NotFound };
            if (order.Status == (int)OrderStatus.Cancelled)
                return new ResponseModel { Message = "Order is Cancelled Cannot Approve", StatusCode = HttpStatusCode.BadRequest };
            if (order.Status == (int)OrderStatus.Approved)
                return new ResponseModel { Message = "Order is Approved", StatusCode = HttpStatusCode.BadRequest };
            if (account.Balance < order.TotalAmount)
                return new ResponseModel { Message = "Unavailble Balance",StatusCode = HttpStatusCode.BadRequest };

            foreach (var item in order.PurchaseOrderItems)
            {
                var product = await _context.Product.GetAsync(x => x.Id == item.ProductId);

                if (product is null)
                {
                    return new ResponseModel
                    {
                        Message = $"Product with Id {item.ProductId} not found",
                        StatusCode = HttpStatusCode.NotFound
                    };
                }

                product.QuantityInStock += item.Quantity;
            }

            Transaction transaction = new Transaction()
            {
                PurchaseOrderId = order.Id,
                Amount = order.TotalAmount,
                TransactionTime = DateTime.Now,
                Description = "Order approved",
                Type = (int)TransactionType.Purchase,
                CompanyAccountId = account.Id,
            };

            await _context.Transaction.AddAsync(transaction);

            order.Status = (int)OrderStatus.Approved;
            account.Balance -= order.TotalAmount;

            await _context.SaveChangesAsync();

            return new ResponseModel
            {
                Message = "Order approved successfully",
                StatusCode = HttpStatusCode.OK
            };



        }
    }
    public enum OrderStatus
    {
        Pending,
        Cancelled,
        Approved,
    }
    public enum TransactionType
    {
        Purchase
    }
}
