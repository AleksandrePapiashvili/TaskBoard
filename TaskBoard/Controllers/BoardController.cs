using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskBoard.Data;
using TaskBoard.Models;

namespace TaskBoard.Controllers
{
    public class BoardController : Controller
    {
        private readonly AppDbContext _db;

        
        public BoardController(AppDbContext db) => _db = db;

        
        public async Task<IActionResult> Index(string? sort)
        {
            IQueryable<TaskItem> query = _db.Tasks;

            
            query = sort switch
            {
                "priority" => query.OrderByDescending(t => t.Priority),
                _ => query.OrderByDescending(t => t.CreatedAt)
            };

            var items = await query.ToListAsync();
            return View(items);
        }

        
        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var task = await _db.Tasks.FindAsync(id);
            if (task == null)
                return NotFound();

            return View(task); 
        }

        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var task = await _db.Tasks.FindAsync(id);
            if (task == null)
                return NotFound();

            _db.Tasks.Remove(task);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        
        [HttpGet]
        public IActionResult Create() => View(new TaskItem());

        
        [HttpPost]
        [ValidateAntiForgeryToken]           
        public async Task<IActionResult> Create(TaskItem model)
        {
            
            if (!ModelState.IsValid)
                return View(model);

            model.Id = Guid.NewGuid();
            model.Status = TaskBoard.Models.TaskStatus.Todo;
            model.CreatedAt = DateTime.UtcNow;

            _db.Tasks.Add(model);            
            await _db.SaveChangesAsync();    

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Move(Guid id, TaskBoard.Models.TaskStatus to)
        {
            var task = await _db.Tasks.FindAsync(id);
            if (task == null) return NotFound();

            
            if (task.Status == TaskBoard.Models.TaskStatus.Todo && to == TaskBoard.Models.TaskStatus.Done)
            {
                
                return RedirectToAction(nameof(Index));
            }

            task.Status = to;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        
        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            var task = await _db.Tasks.FindAsync(id);
            if (task == null) return NotFound();
            return View(task);
        }

        
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var task = await _db.Tasks.FindAsync(id);
            if (task == null) return NotFound();
            return View(task);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, TaskItem model)
        {
            if (id != model.Id) return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var task = await _db.Tasks.FindAsync(id);
            if (task == null) return NotFound();

            
            task.Title = model.Title;
            task.Description = model.Description;
            task.Priority = model.Priority;
            

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

    }
}
