using ERP.Buisness.Abstractions;
using ERP.Buisness.Models.DTO.PurchaseDTOs;
using ERP.Buisness.Models.DTO.SupplierDTOs;
using ERP.Buisness.Models.ResponseModels;
using ERP.Data.Abstractions;
using ERP.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.RegularExpressions;

namespace ERP.Buisness.Implementations
{
    public class SupplierService : ISupplierService
    {
        private readonly IUnitOfWork _context;
        public SupplierService(IUnitOfWork context)
        {
            _context = context;
        }
        public async Task<ResponseModel> CreateSupplierAsync(SupplierCreateDTO supplierDTO)
        {
            var result = SupplierValidation(supplierDTO, out string message);
            if (!result)
            {
                return new ResponseModel { Message = message, StatusCode = HttpStatusCode.BadRequest };
            }   

            var existingSupplier = await _context.Supplier.GetAsync(x => x.Email == supplierDTO.Email);
            if (existingSupplier is not null)
            {
                return new ResponseModel { Message = "A Supplier with this Email already exists", StatusCode = HttpStatusCode.BadRequest };
            }
            Supplier newSupplier = new Supplier
            {
                Name = supplierDTO.Name,
                Email = supplierDTO.Email,  
                Phone = supplierDTO.Phone,
            };

            await _context.Supplier.AddAsync(newSupplier);
            await _context.SaveChangesAsync();
            return new ResponseModel { StatusCode = HttpStatusCode.OK, Message = "Supplier Created Succssfully" };
        }

        public async Task<ResponseModel> DeleteSupplierAsync(int id)
        {
            var supplier = await _context.Supplier.GetAsync(x => x.Id == id);
            if (supplier is null)
            {
                return new ResponseModel { Message = "Supplier not found", StatusCode = HttpStatusCode.NotFound };
            }
            _context.Supplier.Delete(supplier);
            await _context.SaveChangesAsync();
            return new ResponseModel { Message = "Supplier Deleted Successfully", StatusCode = HttpStatusCode.OK };
        }

        public async Task<ResponseModelWithBody<IEnumerable<SupplierDTO>>> GetAllSuppliersAsync()
        {
            var query = _context.Supplier.GetAllAsQueryable();

            var result = await query.Take(100).Select(x => new SupplierDTO
            {
                Name = x.Name,
                Phone = x.Phone,
                Email = x.Email
            }).ToListAsync();

            if (!result.Any())
            {
                return new ResponseModelWithBody<IEnumerable<SupplierDTO>> { Message = "Suppliers Not Found", StatusCode = HttpStatusCode.NotFound };
            }
            return new ResponseModelWithBody<IEnumerable<SupplierDTO>> { Body = result, Message = "Success", StatusCode = HttpStatusCode.OK };
        }

        public async Task<ResponseModelWithBody<SupplierDTO>> GetSupplierByIdAsync(int id)
        {
            var supplier = await _context.Supplier.GetAsync(x => x.Id== id,q => q.Include(x=>x.PurchaseOrders));
            if (supplier is null)
            {
                return new ResponseModelWithBody<SupplierDTO> { Message = "Supplier not found", StatusCode = HttpStatusCode.NotFound };
            }
            SupplierDTO dto = new SupplierDTO
            {
                Email = supplier.Email,
                Name = supplier.Name,
                Phone = supplier.Phone,
                PurchaseOrders = supplier.PurchaseOrders.Select(po => new PurchaseOrderDTO
                {
                    Id = po.Id,
                    OrderDate = po.OrderDate,
                    Status = po.Status,
                    SupplierId = po.SupplierId

                }).ToList()

            };
           
            return new ResponseModelWithBody<SupplierDTO> { Message = "Successfully", StatusCode = HttpStatusCode.OK, Body = dto };
        }

        public async Task<ResponseModel> UpdateSupplierAsync(int id, SupplierUpdateDTO supplierUpdateDTO)
        {
            var supplier = await _context.Supplier.GetAsync(x => x.Id == id);

            if (supplier is null)
                return new ResponseModel { Message = "Not Found", StatusCode = HttpStatusCode.NotFound };

            var isValid = SupplierValidation(supplierUpdateDTO, out string message);
            if (!isValid)
                return new ResponseModel { Message = message, StatusCode = HttpStatusCode.BadRequest };

            supplier.Name = supplierUpdateDTO.Name;
            supplier.Phone = supplierUpdateDTO.Phone;

            _context.Supplier.Update(supplier);
            await _context.SaveChangesAsync();

            return new ResponseModel
            {
                Message = "Updated Successfully",
                StatusCode = HttpStatusCode.OK
            };
        }
        private bool SupplierValidation(SupplierCreateDTO supplier, out string message)
        {
            if (string.IsNullOrWhiteSpace(supplier.Name) || supplier.Name.Length < 3 || supplier.Name.Length > 35)
            {
                message = "Name must be between 3 and 35 characters";
                return false;
            }
            if (string.IsNullOrWhiteSpace(supplier.Email) || supplier.Email.Length < 5 || supplier.Email.Length > 40)
            {
                message = "Email must be between 5 and 40 characters";
                return false;
            }
            if (string.IsNullOrWhiteSpace(supplier.Phone))
            {
                message = "Phone Number Required";
                return false;
            }

            var emailResult = IsValidEmail(supplier.Email);
            if (emailResult == false)  
            {
                message = "Ivalid Email";
                return false;
            }
            var phoneResult = IsValidArmenianPhone(supplier.Phone);
            if (phoneResult == false)
            {
                message = "Invalid Phone Number";
                return false;
            }

            message = "Success";    
            return true;
        }
        private bool SupplierValidation(SupplierUpdateDTO supplier, out string message)
        {
            if (string.IsNullOrWhiteSpace(supplier.Name) || supplier.Name.Length < 3 || supplier.Name.Length > 35)
            {
                message = "Name must be between 3 and 35 characters";
                return false;
            }
            if (string.IsNullOrWhiteSpace(supplier.Phone))
            {
                message = "Phone Number Required";
                return false;
            }

            var phoneResult = IsValidArmenianPhone(supplier.Phone);
            if (phoneResult == false)
            {
                message = "Invalid Phone Number";
                return false;
            }

            message = "Success";
            return true;
        }
        private bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
        private bool IsValidArmenianPhone(string phone)
        {
            return Regex.IsMatch(phone,
                @"^\+374(10|11|33|41|43|44|55|77|91|93|94|95|96|99)\d{6}$");
        }
    }
}
