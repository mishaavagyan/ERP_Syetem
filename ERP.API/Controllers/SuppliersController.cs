using ERP.Buisness.Abstractions;
using ERP.Buisness.Models.DTO.SupplierDTOs;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class SuppliersController : ControllerBase
    {
        private readonly ISupplierService _supplierService;
        public SuppliersController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllSuppliers()
        {
            var result = await _supplierService.GetAllSuppliersAsync();
            if (result.StatusCode == HttpStatusCode.NotFound)
                return NotFound(result.Message);
            return Ok(result);

        }
        [HttpGet]
        public async Task<IActionResult> GetSupplierById([FromQuery]int id)
        {
            var result = await _supplierService.GetSupplierByIdAsync(id);
            if (result.StatusCode == HttpStatusCode.NotFound)
                return NotFound(result.Message);
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> CreateSupplier([FromBody]SupplierCreateDTO supplier)
        {
            var result = await _supplierService.CreateSupplierAsync(supplier);
            if (result.StatusCode == HttpStatusCode.BadRequest)
                return BadRequest(result.Message);
            return Ok(result.Message);

        }
        [HttpPatch]
        public async Task<IActionResult> UpdateSupplier([FromQuery]int id,[FromBody]SupplierUpdateDTO supplier)
        {
            var result = await _supplierService.UpdateSupplierAsync(id,supplier);
            if (result.StatusCode == HttpStatusCode.NotFound)
                return NotFound(result.Message);
            if (result.StatusCode == HttpStatusCode.BadRequest)
                return BadRequest(result.Message);
            return Ok(result.Message);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteSupplier([FromQuery]int id)
        {
            var result = await _supplierService.DeleteSupplierAsync(id);
            if (result.StatusCode == HttpStatusCode.NotFound)
                return NotFound(result.Message);
            return Ok(result.Message);
        }
    }
}
