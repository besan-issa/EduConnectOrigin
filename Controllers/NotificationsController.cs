using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduConnectOrigin.Data;
using System.Security.Claims;

namespace EduConnectOrigin.Controllers
{
    public class NotificationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NotificationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // جلب تنبيهات المستخدم مرتبة من الأحدث إلى الأقدم
            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            return View(notifications);
        }
    }
}