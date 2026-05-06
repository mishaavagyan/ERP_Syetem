using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Buisness.Models.DTO.SupplierDTOs
{
    public class SupplierUpdateDTO
    {
        public string Name { get; set; } = null!;

        public string? Phone { get; set; }
    }
}
