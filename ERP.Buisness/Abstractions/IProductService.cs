using Azure;
using ERP.Buisness.Models.DTO.FiltrModels;
using ERP.Buisness.Models.DTO.ProductDTOs;
using ERP.Buisness.Models.ResponseModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Buisness.Abstractions
{
    public interface IProductService
    {
        public Task<ResponseModel> CreateProductAsync(ProductDTO product);
        public Task<ResponseModelWithBody<IEnumerable<ProductDTO>>> GetAllProducts(FiltrModel filtrModel);
        public Task<ResponseModelWithBody<ProductDTO>> GetProductByIdAsync(int id);
        public Task<ResponseModel> UpdateProductAsync(int id, ProductUpdateDTO product);
        public Task<ResponseModel> DeleteProductAsync(int id);
    }
}
