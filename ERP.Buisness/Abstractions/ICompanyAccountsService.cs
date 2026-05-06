using ERP.Buisness.Models.DTO.CompanyAccountsDTOs;
using ERP.Buisness.Models.ResponseModels;

namespace ERP.Buisness.Abstractions
{
    public interface ICompanyAccountsService
    {
        public Task<ResponseModelWithBody<IEnumerable<CompanyAccountDTO>>> GetAllAccountsAsync();
        public Task<ResponseModelWithBody<CompanyAccountDTO>> GetAccountByIdAsync(int id);    
        public Task<ResponseModel> CreateAccountAsync(CompanyAccountDTO accountDTO);    
        public Task<ResponseModel> UpdateAccountAsync(int id, CompanyAccountUpdateDTO accountDTO);    
        public Task<ResponseModel> DeleteAccountAsync(int id);
    }
}   
