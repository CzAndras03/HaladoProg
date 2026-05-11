using HaladoProgBeadando.Repositories;
using Microsoft.AspNetCore.Mvc;
using HaladoProgBeadando.Data;

namespace HaladoProgBeadando.Controllers
{
    [ApiController]
    [Route("api/notifactions")]
    [Route("api/notifications")]
    public class NotificationController(NotificationRepository notificationRepository) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] long? userId, [FromQuery] long? courseId)
        {
            var notifications = await notificationRepository.GetAllAsync();
            IEnumerable<NotificationEntity> results = notifications;

            if (userId.HasValue)
            {
                results = results.Where(n => n.UserId == userId.Value);
            }

            if (courseId.HasValue)
            {
                results = results.Where(n => n.CourseId == courseId.Value);
            }

            return Ok(results.ToList());
        }
    }
}