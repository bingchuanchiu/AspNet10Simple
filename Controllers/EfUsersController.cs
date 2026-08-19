
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AspNet10Simple.Models;
using System.Linq;

[ApiController]
[Route("[controller]")]
public class EfUsersController : Controller
{
    private readonly IRepository<EfUser> _EfUserRepo;
    private readonly AppDbContext _context;

    public EfUsersController(IRepository<EfUser> EfUserRepo, AppDbContext context)
    {
        _EfUserRepo = EfUserRepo;
        _context = context;
    }

    // GET: EFUSERS
    [HttpGet]
    public async Task<IEnumerable<EfUser>> GetEntities()
    {
        return await _EfUserRepo.GetAllAsync();
    }

    // GET: EFUSERS/Details/5
    public async Task<IActionResult> Details(int? efuserid)
    {
        if (efuserid == null)
        {
            return NotFound();
        }

        var efuser = await _context.EfUsers
            .FirstOrDefaultAsync(m => m.EfUserId == efuserid);
        if (efuser == null)
        {
            return NotFound();
        }

        return View(efuser);
    }

    // GET: EFUSERS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: EFUSERS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EfUserId,UserTypeId,Username,Firstname,Lastname,Emplid,Email,EmailNotifications,Thumbnail,IsDisabled,CreatedAt,UpdatedAt,CreatedBy,UpdatedBy,EfConfirmatonCodes,EfPasswords,EfUserAssignedCellCarriers,EfUserAssignedGroups,EfUserAssignedRoles")] EfUser efuser)
    {
        if (ModelState.IsValid)
        {
            _context.Add(efuser);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(efuser);
    }

    // GET: EFUSERS/Edit/5
    public async Task<IActionResult> Edit(int? efuserid)
    {
        if (efuserid == null)
        {
            return NotFound();
        }

        var efuser = await _context.EfUsers.FindAsync(efuserid);
        if (efuser == null)
        {
            return NotFound();
        }
        return View(efuser);
    }

    // POST: EFUSERS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? efuserid, [Bind("EfUserId,UserTypeId,Username,Firstname,Lastname,Emplid,Email,EmailNotifications,Thumbnail,IsDisabled,CreatedAt,UpdatedAt,CreatedBy,UpdatedBy,EfConfirmatonCodes,EfPasswords,EfUserAssignedCellCarriers,EfUserAssignedGroups,EfUserAssignedRoles")] EfUser efuser)
    {
        if (efuserid != efuser.EfUserId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(efuser);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EfUserExists(efuser.EfUserId))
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
        return View(efuser);
    }

    // GET: EFUSERS/Delete/5
    public async Task<IActionResult> Delete(int? efuserid)
    {
        if (efuserid == null)
        {
            return NotFound();
        }

        var efuser = await _context.EfUsers
            .FirstOrDefaultAsync(m => m.EfUserId == efuserid);
        if (efuser == null)
        {
            return NotFound();
        }

        return View(efuser);
    }

    // POST: EFUSERS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? efuserid)
    {
        var efuser = await _context.EfUsers.FindAsync(efuserid);
        if (efuser != null)
        {
            _context.EfUsers.Remove(efuser);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EfUserExists(int? efuserid)
    {
        return _context.EfUsers.Any(e => e.EfUserId == efuserid);
    }
}
