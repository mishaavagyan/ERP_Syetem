using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Buisness.Models.DTO.CompanyAccountsDTOs
{
    public class CompanyAccountDTO
    {
        public string? AccountName { get; set; }

        public decimal Balance { get; set; }

        public string? Currency { get; set; }
    }
}
