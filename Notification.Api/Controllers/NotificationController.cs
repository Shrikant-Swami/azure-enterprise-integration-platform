using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Notification.Api.DTOs;
using Notification.Api.Services.Interfaces;

namespace Notification.Api.Controllers
{
    [Route("api/notification")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly
        INotificationService _service;

        public NotificationController(
            INotificationService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            CreateNotificationRequest request)
        {
            var result =
                await _service
                .SendNotificationAsync(
                    request);

            return Ok(result);
        }
    }
}
