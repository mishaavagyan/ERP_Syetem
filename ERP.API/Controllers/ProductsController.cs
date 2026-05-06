using ERP.Buisness.Abstractions;
using ERP.Buisness.Models.DTO.FiltrModels;
using ERP.Buisness.Models.DTO.ProductDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Net;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts([FromQuery] FiltrModel filtrModel)
        {
            var result = await _productService.GetAllProducts(filtrModel);
            if (result.StatusCode == HttpStatusCode.BadRequest)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetProductById([FromQuery] int id)
        {
            var result = await _productService.GetProductByIdAsync(id);
            if (result.StatusCode == HttpStatusCode.NotFound)
                return NotFound(result.Message);
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> CreateProduct(ProductDTO product)
        {
            var result = await _productService.CreateProductAsync(product);
            if (result.StatusCode == HttpStatusCode.BadRequest)
                return BadRequest(result.Message);
            return Ok(result.Message);
        }
        [HttpPatch]
        public async Task<IActionResult> UpdateProduct(int id, ProductUpdateDTO product)
        {
            var result = await _productService.UpdateProductAsync(id, product);
            if (result.StatusCode == HttpStatusCode.BadRequest)
                return BadRequest(result.Message);
            if (result.StatusCode == HttpStatusCode.NotFound)
                return NotFound(result.Message);
            return Ok(result.Message);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var result = await _productService.DeleteProductAsync(id);
            if (result.StatusCode == HttpStatusCode.NotFound)
                return NotFound(result.Message);
            return Ok(result.Message);
        }
    }
}
