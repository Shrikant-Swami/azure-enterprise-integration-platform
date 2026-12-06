using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Customer.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/health")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                Status = "Healthy",
                Service = "Customer API",
                Time = DateTime.UtcNow
            });
        }

        //[HttpGet]
        //public IActionResult Get()
        //{
        //    return Ok(new
        //    {
        //        Message = "JWT Valid"
        //    });
        //}
    }
}
