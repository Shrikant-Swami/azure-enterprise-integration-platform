using Customer.Api.Data;
using Customer.Api.DTOs;
using Customer.Api.Entities;
using Customer.Api.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Customer.Api.Controllers
{
    [Route("api/customer")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
       
        private readonly ICustomerService _service; 

        public CustomerController( ICustomerService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCustomerRequest request)
        {
            var result =  await _service.CreateAsync(request);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult>GetAll()
        {
            var result = await _service.GetAllAsync();         
            return Ok(result);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult>    GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}
