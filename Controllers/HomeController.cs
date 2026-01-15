using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using EduConnectOrigin.Data;
using EduConnectOrigin.Models;
using System.Diagnostics;

namespace EduConnectOrigin.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                var userId = _userManager.GetUserId(User);

                // Õ”«» «·≈Õ’«∆Ì«  »‰«¡ ⁄·Ï «·„” Œœ„ «·Õ«·Ì
                ViewBag.StudentCount = _context.Students.Count(s => s.ParentId == userId);
                ViewBag.ActiveComplaints = _context.Complaints.Count(c => c.ParentId == userId && c.Status == "Active");
                ViewBag.SolvedComplaints = _context.Complaints.Count(c => c.ParentId == userId && c.Status == "Solved");
            }
            else
            {
                ViewBag.StudentCount = 0;
                ViewBag.ActiveComplaints = 0;
                ViewBag.SolvedComplaints = 0;
            }

            return View();
        }

        // --- «·’›Õ«  «· ⁄—Ì›Ì… ---

        public IActionResult About()
        {
            return View();
        }

        public IActionResult HowItWorks()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}