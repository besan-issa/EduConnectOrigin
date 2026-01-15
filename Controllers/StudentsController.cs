using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EduConnectOrigin.Data;
using EduConnectOrigin.Models;
using System.Security.Claims; // ضروري جداً للحصول على معرف المستخدم الحالي

namespace EduConnectOrigin.Controllers
{
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Students
        // تعديل: عرض طلاب ولي الأمر المسجل حالياً فقط
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // الحصول على ID ولي الأمر

            var students = _context.Students
                .Where(s => s.ParentId == userId) // تصفية الأبناء بناءً على المستخدم
                .Include(s => s.School)
                .Include(s => s.Parent);

            return View(await students.ToListAsync());
        }

        // GET: Students/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var student = await _context.Students
                .Include(s => s.Parent)
                .Include(s => s.School)
                .FirstOrDefaultAsync(m => m.Id == id && m.ParentId == userId); // التأكد أن الطالب يخص المستخدم

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            ViewData["SchoolId"] = new SelectList(_context.Schools, "Id", "Name");
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FullName,SchoolId")] Student student)
        {
            // 1. جلب معرف المستخدم الحالي يدوياً وتعيينه للطالب
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            student.ParentId = userId;

            // 2. إزالة ParentId من فحص الصلاحية لأنه يتم تعيينه برمجياً وليس من الفورم
            ModelState.Remove("ParentId");
            ModelState.Remove("Parent"); // إذا كان هناك Navigation Property

            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index)); // سيعيدك لصفحة الأبناء بعد النجاح
            }

            // إذا فشل الأمر، نعيد عرض الصفحة مع الأخطاء
            ViewData["SchoolId"] = new SelectList(_context.Schools, "Id", "Name", student.SchoolId);
            return View(student);
        }
        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            // البحث عن الطالب بشرط أن يكون تابعاً لهذا المستخدم
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Id == id && s.ParentId == userId);

            if (student == null)
            {
                return NotFound();
            }

            ViewData["SchoolId"] = new SelectList(_context.Schools, "Id", "Name", student.SchoolId);
            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,SchoolId")] Student student)
        {
            if (id != student.Id)
            {
                return NotFound();
            }

            // إعادة تعيين ParentId لضمان عدم تغييره في الـ Edit
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            student.ParentId = userId;

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(student);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(student.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["SchoolId"] = new SelectList(_context.Schools, "Id", "Name", student.SchoolId);
            return View(student);
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var student = await _context.Students
                .Include(s => s.Parent)
                .Include(s => s.School)
                .FirstOrDefaultAsync(m => m.Id == id && m.ParentId == userId);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Id == id && s.ParentId == userId);

            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool StudentExists(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return _context.Students.Any(e => e.Id == id && e.ParentId == userId);
        }
    }
}