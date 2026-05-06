using ERP.Buisness.Abstractions;
using ERP.Buisness.Models.DTO.FiltrModels;
using ERP.Buisness.Models.DTO.ProductDTOs;
using ERP.Buisness.Models.ResponseModels;
using ERP.Data.Abstractions;
using ERP.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace ERP.Buisness.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _context;
        public ProductService(IUnitOfWork context)
        {
            _context = context;
        }
        public async Task<ResponseModel> CreateProductAsync(ProductDTO product)
        {
            var result = ProductValidation(product, out string message);
            if (!result)
            {
                return new ResponseModel { Message = message, StatusCode = HttpStatusCode.BadRequest };
            }

            var existingProduct = await _context.Product.GetAsync(x => x.Sku == product.Sku);
            if (existingProduct is not null)
            {
                return new ResponseModel { Message = "A product with this Sku already exists", StatusCode = HttpStatusCode.BadRequest };
            }
            Product newProduct = new Product()
            {
                Name = product.Name,
                Price = product.Price,
                QuantityInStock = product.QuantityInStock,
                Sku = product.Sku
            };

            await _context.Product.AddAsync(newProduct);
            await _context.SaveChangesAsync();
            return new ResponseModel { StatusCode = HttpStatusCode.OK, Message = "Product Created Succssfully" };
        }

        public async Task<ResponseModel> DeleteProductAsync(int id)
        {
            var product = await _context.Product.GetAsync(x => x.Id == id);
            if (product is null)
            {
                return new ResponseModel { Message = "Product not found", StatusCode = HttpStatusCode.NotFound };
            }
            _context.Product.Delete(product);
            await _context.SaveChangesAsync();
            return new ResponseModel { Message = "Product Deleted Successfully", StatusCode = HttpStatusCode.OK };
        }

        public async Task<ResponseModelWithBody<IEnumerable<ProductDTO>>> GetAllProducts(FiltrModel filtrModel)
        {
            var query = _context.Product.GetAllAsQueryable();

            if (!string.IsNullOrWhiteSpace(filtrModel.Name))
                query = query.Where(x => x.Name.Contains(filtrModel.Name));

            if (filtrModel.MinPrice > 0 && filtrModel.MaxPrice >= filtrModel.MinPrice)
                query = query.Where(x => x.Price >= filtrModel.MinPrice &&
                                         x.Price <= filtrModel.MaxPrice);

            if (filtrModel.MinStock > 0 && filtrModel.MaxStock >= filtrModel.MinStock)
                query = query.Where(x => x.QuantityInStock >= filtrModel.MinStock &&
                                         x.QuantityInStock <= filtrModel.MaxStock);

            var result = await query.Take(100).Select(x => new ProductDTO
            {
                Name = x.Name,
                Price = x.Price,
                QuantityInStock = x.QuantityInStock,
                Sku = x.Sku
            }).ToListAsync();

            if (!result.Any())
            {
                return new ResponseModelWithBody<IEnumerable<ProductDTO>> { Message = "Products Not Found", StatusCode = HttpStatusCode.BadRequest };
            }
            return new ResponseModelWithBody<IEnumerable<ProductDTO>> { StatusCode = HttpStatusCode.OK, Body = result, Message = "Success" };
        }

        public async Task<ResponseModelWithBody<ProductDTO>> GetProductByIdAsync(int id)
        {
            var product = await _context.Product.GetAsync(x => x.Id == id);
            if (product is null)
            {
                return new ResponseModelWithBody<ProductDTO> { Message = "Product not found", StatusCode = HttpStatusCode.NotFound };
            }
            ProductDTO dto = new ProductDTO
            {
                Name = product.Name,
                Price = product.Price,
                QuantityInStock = product.QuantityInStock,
                Sku = product.Sku
            };
            return new ResponseModelWithBody<ProductDTO> { Message = "Successfully", StatusCode = HttpStatusCode.OK, Body = dto };
        }

        public async Task<ResponseModel> UpdateProductAsync(int id, ProductUpdateDTO updateDTO)
        {
            var product = await _context.Product.GetAsync(x => x.Id == id);

            if (product is null)
                return new ResponseModel { Message = "Not Found", StatusCode = HttpStatusCode.NotFound };

            var isValid = ProductValidation(updateDTO, out string message);
            if (!isValid)
                return new ResponseModel { Message = message, StatusCode = HttpStatusCode.BadRequest };

            product.Price = updateDTO.Price;
            product.Name = updateDTO.Name;
            product.QuantityInStock = updateDTO.QuantityInStock;

            _context.Product.Update(product);
            await _context.SaveChangesAsync();

            return new ResponseModel
            {
                Message = "Updated Successfully",
                StatusCode = HttpStatusCode.OK
            };
        }
        public bool ProductValidation (ProductDTO product, out string message)
        {
            if (string.IsNullOrWhiteSpace(product.Name) || product.Name.Length < 3 || product.Name.Length > 35)
            {
                message = "Name must be between 3 and 35 characters";
                return false;
            }
            if (string.IsNullOrWhiteSpace(product.Sku) || product.Sku.Length < 3 || product.Sku.Length > 15)
            {
                message = "Sku must be between 3 and 15 characters";
                return false;
            }

            if (product.Price < 0 || product.Price > 1000001)
            {
                message = "Price  must be beetwen 1 - 1000000 AMD ";
                return false;
            }

            if (product.QuantityInStock <= 0 || product.QuantityInStock > 101)
            {
                message = "Quantity must be beetwen 1 - 100 pieces ";
                return false;
            }
            message = "Success";
            return true;
        } 
        public bool ProductValidation (ProductUpdateDTO product, out string message)
        {
            if (string.IsNullOrWhiteSpace(product.Name) || product.Name.Length < 3 || product.Name.Length > 35)
            {
                message = "Name must be between 3 and 35 characters";
                return false;
            }

            if (product.Price < 0 || product.Price > 1000001)
            {
                message = "Price  must be beetwen 1 - 1000000 AMD ";
                return false;
            }

            if (product.QuantityInStock <= 0 || product.QuantityInStock > 101)
            {
                message = "Quantity must be beetwen 1 - 100 pieces ";
                return false;
            }
            message = "Success";
            return true;
        }
    }
}
