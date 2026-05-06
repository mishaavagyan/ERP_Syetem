using ERP.Buisness.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ERP.Buisness.Models.DTO.ProductDTOs
{
    public class ProductDTO
    {
        public string Name { get; set; } = null!;

        public decimal Price { get; set; }

        public int QuantityInStock { get; set; }

        public string Sku { get; set; } = null!;
    }
}
