using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Buisness.Models.DTO.CompanyAccountsDTOs
{
    public class CompanyAccountUpdateDTO
    {
        public string? AccountName { get; set; }

        public decimal Balance { get; set; }
    }
}
