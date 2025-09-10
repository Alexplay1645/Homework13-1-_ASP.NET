using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskManagerApp.Data;
using TaskManagerApp.Models;

namespace TaskManagerApp.Controllers
{
    [Authorize]
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TasksController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string search)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var tasks = _context.TaskNotes
                        .Where(t => t.UserId == userId)
                        .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                tasks = tasks.Where(t => t.Title.Contains(search));

            return View(tasks.ToList());
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TaskNote task)
        {
            if (!ModelState.IsValid) return View(task);

            task.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            _context.TaskNotes.Add(task);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var task = _context.TaskNotes.Find(id);
            if (task != null)
            {
                if (task.UserId != User.FindFirstValue(ClaimTypes.NameIdentifier))
                    return Forbid();

                _context.TaskNotes.Remove(task);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
