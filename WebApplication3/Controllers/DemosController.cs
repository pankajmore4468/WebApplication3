using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Data;
using WebApplication3.Models;

namespace WebApplication3.Controllers;

public class DemosController : Controller
{
    private readonly ApplicationDbContext _context;

    public DemosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Demos
    public async Task<IActionResult> Index()
    {
        return View(await _context.Demos.AsNoTracking().ToListAsync());
    }

    // GET: Demos/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var demo = await _context.Demos.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        if (demo == null)
        {
            return NotFound();
        }

        return View(demo);
    }

    // GET: Demos/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Demos/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Description,DemoDate,IsActive")] Demo demo)
    {
        if (ModelState.IsValid)
        {
            _context.Add(demo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(demo);
    }

    // GET: Demos/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var demo = await _context.Demos.FindAsync(id);
        if (demo == null)
        {
            return NotFound();
        }

        return View(demo);
    }

    // POST: Demos/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,DemoDate,IsActive")] Demo demo)
    {
        if (id != demo.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(demo);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DemoExists(demo.Id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(demo);
    }

    // GET: Demos/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var demo = await _context.Demos.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        if (demo == null)
        {
            return NotFound();
        }

        return View(demo);
    }

    // POST: Demos/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var demo = await _context.Demos.FindAsync(id);
        if (demo != null)
        {
            _context.Demos.Remove(demo);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool DemoExists(int id)
    {
        return _context.Demos.Any(e => e.Id == id);
    }
}
