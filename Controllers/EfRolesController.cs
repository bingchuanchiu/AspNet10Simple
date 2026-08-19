
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AspNet10Simple.Models;

[ApiController]
[Route("[controller]")]
public class EfRolesController : Controller
{
    private readonly IRepository<EfRole> _EfRoleRepo;
    private readonly AppDbContext _context;

    public EfRolesController(IRepository<EfRole> EfRoleRepo, AppDbContext context)
    {
        _EfRoleRepo = EfRoleRepo;
        _context = context;
    }

    // GET: EFROLES
    [HttpGet]
    public async Task<IEnumerable<EfRole>> GetEntities()
    {
        return await _EfRoleRepo.GetAllAsync();
    }


    // GET: EFROLES/Details/5
    public async Task<IActionResult> Details(int? efroleid)
    {
        if (efroleid == null)
        {
            return NotFound();
        }

        var efrole = await _context.EfRoles
            .FirstOrDefaultAsync(m => m.EfRoleId == efroleid);
        if (efrole == null)
        {
            return NotFound();
        }

        return View(efrole);
    }

    // GET: EFROLES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: EFROLES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EfRoleId,RoleName,DisplayName,Description,CreatedBy,UpdatedBy,CreatedAt,UpdatedAt,DeletedAt,EfGroupAssignedRoles,EfRoleAssignedPermissions,EfUserAssignedRoles")] EfRole efrole)
    {
        if (ModelState.IsValid)
        {
            _context.Add(efrole);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(efrole);
    }

    // GET: EFROLES/Edit/5
    public async Task<IActionResult> Edit(int? efroleid)
    {
        if (efroleid == null)
        {
            return NotFound();
        }

        var efrole = await _context.EfRoles.FindAsync(efroleid);
        if (efrole == null)
        {
            return NotFound();
        }
        return View(efrole);
    }

    // POST: EFROLES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? efroleid, [Bind("EfRoleId,RoleName,DisplayName,Description,CreatedBy,UpdatedBy,CreatedAt,UpdatedAt,DeletedAt,EfGroupAssignedRoles,EfRoleAssignedPermissions,EfUserAssignedRoles")] EfRole efrole)
    {
        if (efroleid != efrole.EfRoleId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(efrole);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EfRoleExists(efrole.EfRoleId))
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
        return View(efrole);
    }

    // GET: EFROLES/Delete/5
    public async Task<IActionResult> Delete(int? efroleid)
    {
        if (efroleid == null)
        {
            return NotFound();
        }

        var efrole = await _context.EfRoles
            .FirstOrDefaultAsync(m => m.EfRoleId == efroleid);
        if (efrole == null)
        {
            return NotFound();
        }

        return View(efrole);
    }

    // POST: EFROLES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? efroleid)
    {
        var efrole = await _context.EfRoles.FindAsync(efroleid);
        if (efrole != null)
        {
            _context.EfRoles.Remove(efrole);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EfRoleExists(int? efroleid)
    {
        return _context.EfRoles.Any(e => e.EfRoleId == efroleid);
    }
}
