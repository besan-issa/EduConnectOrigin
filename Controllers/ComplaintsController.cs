using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EduConnectOrigin.Data;
using EduConnectOrigin.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using System.IO;

namespace EduConnectOrigin.Controllers
{
    [Authorize]
    public class ComplaintsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ComplaintsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var complaints = _context.Complaints
                .Include(c => c.Category)
                .Include(c => c.School)
                .Include(c => c.Student)
                .Where(c => c.ParentId == userId);

            return View(await complaints.ToListAsync());
        }

        public IActionResult Create()
        {
            var userId = _userManager.GetUserId(User);
            var myStudents = _context.Students.Where(s => s.ParentId == userId).ToList();

            if (!myStudents.Any())
            {
                TempData["ErrorMessage"] = "يجب إضافة طالب أولاً قبل تقديم شكوى.";
                return RedirectToAction("Create", "Students");
            }

            ViewData["StudentId"] = new SelectList(myStudents, "Id", "FullName");
            ViewData["CategoryId"] = new SelectList(_context.ComplaintCategories, "Id", "Name");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Description,StudentId,CategoryId,SchoolId")] Complaint complaint, IFormFile[] attachments)
        {
            var userId = _userManager.GetUserId(User);

            // حذف التحقق من الكائنات المرتبطة لأننا سنملؤها يدوياً
            ModelState.Remove("Parent");
            ModelState.Remove("ParentId");
            ModelState.Remove("School");
            ModelState.Remove("Category");
            ModelState.Remove("Student");

            if (ModelState.IsValid)
            {
                complaint.ParentId = userId;
                complaint.CreatedAt = DateTime.Now;
                complaint.Status = "New";

                // تأكيد إضافي لربط المدرسة في حال لم يصل المعرف من الفيو
                if (complaint.SchoolId == 0)
                {
                    var student = await _context.Students.FindAsync(complaint.StudentId);
                    if (student != null) complaint.SchoolId = student.SchoolId;
                }

                _context.Add(complaint);
                await _context.SaveChangesAsync();

                if (attachments != null && attachments.Length > 0)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    foreach (var file in attachments)
                    {
                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }

                        var attachment = new Attachment
                        {
                            FileName = file.FileName,
                            FilePath = "/uploads/" + uniqueFileName,
                            ComplaintId = complaint.Id,
                            ContentType = file.ContentType
                        };
                        _context.Attachments.Add(attachment);
                    }
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["StudentId"] = new SelectList(_context.Students.Where(s => s.ParentId == userId), "Id", "FullName", complaint.StudentId);
            ViewData["CategoryId"] = new SelectList(_context.ComplaintCategories, "Id", "Name", complaint.CategoryId);
            return View(complaint);
        }

        // دالة جلب المدرسة لاستخدامها في AJAX
        [HttpGet]
        public async Task<JsonResult> GetSchoolByStudent(int studentId)
        {
            var student = await _context.Students
                .Include(s => s.School)
                .FirstOrDefaultAsync(s => s.Id == studentId);

            if (student != null && student.School != null)
            {
                return Json(new { schoolId = student.SchoolId, schoolName = student.School.Name });
            }
            return Json(null);
        }
    }
}