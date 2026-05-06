using ERP.Buisness.Abstractions;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class TransactionController: ControllerBase
    {
        private readonly ITransactionService _transactionService;
        public TransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllTransactions()
        {
            var result = await _transactionService.GetAllTransactionsAsync();
            if (result.StatusCode == HttpStatusCode.NotFound)
                return NotFound(result.Message);
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetTransactionByOrderId(int id)
        {
            var result = await _transactionService.GetTransactionByIdAsync(id);
            if (result.StatusCode == HttpStatusCode.NotFound)
                return NotFound(result.Message);
            return Ok(result);
        }
    }
}
