using ERP.Buisness.Abstractions;
using ERP.Buisness.Models.DTO.CompanyAccountsDTOs;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class CompanyAccountsController : ControllerBase
    {
        private readonly ICompanyAccountsService _accountService;
        public CompanyAccountsController(ICompanyAccountsService accountService)
        {
            _accountService = accountService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAccounts()
        {
            var result = await _accountService.GetAllAccountsAsync(); 
            if (result.StatusCode == HttpStatusCode.NotFound)
                return NotFound(result.Message);
            return Ok(result);

        }
        [HttpGet]
        public async Task<IActionResult> GetAccountById([FromQuery] int id) 
        {
            var result = await _accountService.GetAccountByIdAsync(id);
            if (result.StatusCode == HttpStatusCode.NotFound)
                return NotFound(result.Message);
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> CreateAccount([FromBody] CompanyAccountDTO account)
        {
            var result = await _accountService.CreateAccountAsync(account);
            if (result.StatusCode == HttpStatusCode.BadRequest)
                return BadRequest(result.Message);  
            return Ok(result.Message);

        }
        [HttpPatch]
        public async Task<IActionResult> UpdateAccount([FromQuery] int id, [FromBody] CompanyAccountUpdateDTO account)
        {
            var result = await _accountService.UpdateAccountAsync(id, account);
            if (result.StatusCode == HttpStatusCode.NotFound)
                return NotFound(result.Message);
            if (result.StatusCode == HttpStatusCode.BadRequest)
                return BadRequest(result.Message);
            return Ok(result.Message);
        }
        [HttpDelete]    
        public async Task<IActionResult> DeleteAccount([FromQuery] int id)
        {
            var result = await _accountService.DeleteAccountAsync(id);
            if (result.StatusCode == HttpStatusCode.NotFound)
                return NotFound(result.Message);
            return Ok(result.Message);
        }

    }
}
