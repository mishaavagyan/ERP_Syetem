using ERP.Buisness.Abstractions;
using ERP.Buisness.Models.DTO.TransactionDTOs;
using ERP.Buisness.Models.ResponseModels;
using ERP.Data.Abstractions;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace ERP.Buisness.Implementations
{
    public class TransactionService : ITransactionService
    {
        private readonly IUnitOfWork _context;
        public TransactionService(IUnitOfWork context)
        {
            _context = context;
        }
        public async Task<ResponseModelWithBody<IEnumerable<TransactionDTO>>> GetAllTransactionsAsync()
        {
            var transactions = _context.Transaction.GetAllAsQueryable();

            var result = await transactions.Take(100).Select(x => new TransactionDTO
            {
                Id = x.Id,
                Amount = x.Amount,
                Description = x.Description,
                PurchaseOrderId = x.PurchaseOrderId,
                TransactionTime = x.TransactionTime,
                CompanyAccountId = x.CompanyAccountId,
                Type = x.Type

            }).ToListAsync();

            if (!result.Any())
            {
                return new ResponseModelWithBody<IEnumerable<TransactionDTO>> { Message = "Transactions Not Found", StatusCode = HttpStatusCode.NotFound };
            }
            return new ResponseModelWithBody<IEnumerable<TransactionDTO>> { Body = result, Message = "Success", StatusCode = HttpStatusCode.OK };
        }

        public async Task<ResponseModelWithBody<TransactionDTO>> GetTransactionByIdAsync(int id)
        {
            var transaction = await _context.Transaction.GetAsync(x => x.Id == id);
            if (transaction is null)
                return new ResponseModelWithBody<TransactionDTO> { Message = "Transaction not Found", StatusCode = HttpStatusCode.NotFound };
            TransactionDTO transactionDTO = new TransactionDTO
            {
                Amount = transaction.Amount,
                Description = transaction.Description,
                Id = transaction.Id,
                PurchaseOrderId = transaction.PurchaseOrderId,
                TransactionTime = transaction.TransactionTime,
                Type = transaction.Type
            };
            return new ResponseModelWithBody<TransactionDTO> { Body = transactionDTO, Message = "Success", StatusCode = HttpStatusCode.OK };

        }
    }
}
