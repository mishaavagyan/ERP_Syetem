using ERP.Buisness.Abstractions;
using ERP.Buisness.Models.DTO.PurchaseDTOs;
using ERP.Data.Abstractions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class PurchaseOrdersController : ControllerBase
    {
        private readonly IPurchaseService _purchaseService;
        public PurchaseOrdersController(IPurchaseService purchaseService)
        {
            _purchaseService = purchaseService;
           
        }
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var result = await _purchaseService.GetAllOrdersAsync();
            if (result.StatusCode == HttpStatusCode.NotFound)
                return NotFound(result.Message);
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetOrderById([FromQuery]int id)
           {
            var result = await _purchaseService.GetOrderByIdAsync(id);
            if (result.StatusCode == HttpStatusCode.NotFound)
                return NotFound(result.Message);
            return Ok(result);

        }
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody]CreatePurchaseOrderDTO createPurchaseOrderDTO)
        {
            var result = await _purchaseService.CreateOrderAsync(createPurchaseOrderDTO);
            if (result.StatusCode == HttpStatusCode.NotFound)
                return NotFound(result.Message);
            return Ok(result);
        }
        [HttpPatch]
        public async Task<IActionResult> ApproveOrder(int id, int accountId)
        {
            var result = await _purchaseService.ApproveOrderAsync(id,accountId);
            if (result.StatusCode == HttpStatusCode.NotFound)
                return NotFound(result.Message);
            if (result.StatusCode == HttpStatusCode.BadRequest)
                return BadRequest(result.Message);
            return Ok(result.Message);
        }
        [HttpDelete]
        public async Task<IActionResult> CancelOrder([FromQuery]int id)
        {
            var result = await _purchaseService.CancelOrderAsync(id);
            if (result.StatusCode == HttpStatusCode.NotFound)
                return NotFound(result.Message);
            if (result.StatusCode == HttpStatusCode.BadRequest)
                return BadRequest(result.Message);
            return Ok(result.Message);
        }
    }
}
