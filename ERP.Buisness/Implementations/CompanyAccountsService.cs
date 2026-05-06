using ERP.Buisness.Abstractions;
using ERP.Buisness.Models.DTO.CompanyAccountsDTOs;
using ERP.Buisness.Models.ResponseModels;
using ERP.Data.Abstractions;
using ERP.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Buisness.Implementations
{
    public class CompanyAccountsService : ICompanyAccountsService
    {
        private readonly IUnitOfWork _context;
        public CompanyAccountsService(IUnitOfWork context)
        {
            _context = context;
        }
        public async Task<ResponseModel> CreateAccountAsync(CompanyAccountDTO accountDTO)
        {
            var result = AccountValidation(accountDTO, out string message);
            if (!result)
            {
                return new ResponseModel { Message = message, StatusCode = HttpStatusCode.BadRequest };
            }

            CompanyAccount account = new CompanyAccount()
            {
                AccountName = accountDTO.AccountName,
                Balance = accountDTO.Balance,
                Currency = accountDTO.Currency,
            };

            await _context.CompanyAccount.AddAsync(account);
            await _context.SaveChangesAsync();
            return new ResponseModel { StatusCode = HttpStatusCode.OK, Message = "Account Created Succssfully" };
        }

        public async Task<ResponseModel> DeleteAccountAsync(int id)
        {
            var account = await _context.CompanyAccount.GetAsync(x => x.Id == id);
            if (account is null)
            {
                return new ResponseModel { Message = "Account not found", StatusCode = HttpStatusCode.NotFound };
            }
            _context.CompanyAccount.Delete(account);
            await _context.SaveChangesAsync();
            return new ResponseModel { Message = "Account Deleted Successfully", StatusCode = HttpStatusCode.OK };
        }

        public async Task<ResponseModelWithBody<CompanyAccountDTO>> GetAccountByIdAsync(int id)
        {
            var account = await _context.CompanyAccount.GetAsync(x => x.Id == id);
            if (account is null)
            {
                return new ResponseModelWithBody<CompanyAccountDTO> { Message = "Account not found", StatusCode = HttpStatusCode.NotFound };
            }

            CompanyAccountDTO accountDTO = new CompanyAccountDTO
            {
                AccountName = account.AccountName,
                Balance = account.Balance,
                Currency = account.Currency,
            };

            return new ResponseModelWithBody<CompanyAccountDTO> { Message = "Successfully", StatusCode = HttpStatusCode.OK, Body = accountDTO };
        }

        public async Task<ResponseModelWithBody<IEnumerable<CompanyAccountDTO>>> GetAllAccountsAsync()
        {
            var accounts = _context.CompanyAccount.GetAllAsQueryable();

            var result = await accounts.Take(100).Select(x => new CompanyAccountDTO
            {
                AccountName = x.AccountName,
                Balance = x.Balance,
                Currency = x.Currency,
            }).ToListAsync();
            if (!result.Any())
            {   
                return new ResponseModelWithBody<IEnumerable<CompanyAccountDTO>> { Message = "Acconts Not Found", StatusCode = HttpStatusCode.NotFound };
            }
            return new ResponseModelWithBody<IEnumerable<CompanyAccountDTO>> { StatusCode = HttpStatusCode.OK, Message = "Success", Body = result };
        }

        public async Task<ResponseModel> UpdateAccountAsync(int id, CompanyAccountUpdateDTO accountDTO)
        {
            var account = await _context.CompanyAccount.GetAsync(x => x.Id == id);

            if (account is null)
                return new ResponseModel { Message = "Not Found", StatusCode = HttpStatusCode.NotFound };

            var isValid = AccountValidation(accountDTO, out string message);
            if (!isValid)
                return new ResponseModel { Message = message, StatusCode = HttpStatusCode.BadRequest };

            account.AccountName = accountDTO.AccountName;
            account.Balance = accountDTO.Balance;

            _context.CompanyAccount.Update(account);
            await _context.SaveChangesAsync();

            return new ResponseModel
            {
                Message = "Updated Successfully",
                StatusCode = HttpStatusCode.OK
            };
        }
        private bool AccountValidation(CompanyAccountDTO account, out string message)
        {
            if (string.IsNullOrWhiteSpace(account.AccountName) || account.AccountName.Length < 3 || account.AccountName.Length > 35)
            {
                message = "Name must be between 3 and 35 characters";
                return false;
            }
            if (account.Balance < 0 || account.Balance > 1000000)
            {
                message = "you can add from 0 to 1,000,000 currency at a time";
                return false;
            }

            message = "Success";
            return true;
        }
        private bool AccountValidation(CompanyAccountUpdateDTO account, out string message)
        {
            if (string.IsNullOrWhiteSpace(account.AccountName) || account.AccountName.Length < 3 || account.AccountName.Length > 35)
            {
                message = "Name must be between 3 and 35 characters";
                return false;
            }
            if (account.Balance < 0 || account.Balance > 1000000)
            {
                message = "you can add from 0 to 1,000,000 currency at a time";
                return false;
            }

            message = "Success";
            return true;
        }
    }
}
