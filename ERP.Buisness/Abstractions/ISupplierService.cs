using ERP.Buisness.Models.DTO.SupplierDTOs;
using ERP.Buisness.Models.ResponseModels;
using ERP.Data.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Buisness.Abstractions
{
    public interface ISupplierService
    {
        public  Task<ResponseModelWithBody<IEnumerable<SupplierDTO>>> GetAllSuppliersAsync();
        public Task<ResponseModelWithBody<SupplierDTO>> GetSupplierByIdAsync(int id);
        public Task<ResponseModel> CreateSupplierAsync(SupplierCreateDTO supplierDTO);
        public Task<ResponseModel> UpdateSupplierAsync(int id ,SupplierUpdateDTO supplierDTO);
        public Task<ResponseModel> DeleteSupplierAsync(int id);
    }
}
