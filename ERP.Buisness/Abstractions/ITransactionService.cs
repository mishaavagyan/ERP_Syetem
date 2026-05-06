using ERP.Buisness.Models.DTO.TransactionDTOs;
using ERP.Buisness.Models.ResponseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Buisness.Abstractions
{
    public interface ITransactionService
    {
        public Task<ResponseModelWithBody<IEnumerable<TransactionDTO>>> GetAllTransactionsAsync();
        public Task<ResponseModelWithBody<TransactionDTO>> GetTransactionByIdAsync(int id);    
    }   
}
