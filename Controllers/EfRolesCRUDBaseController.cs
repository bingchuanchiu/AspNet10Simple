using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AspNet10Simple.Models;
using System.Linq;

[Route("api/EfRoleCRUDBase")]
public class EfRoleCRUDBaseController : BaseCrudController<EfRole>
{
    public EfRoleCRUDBaseController(IRepository<EfRole> EfRoleRepo) : base(EfRoleRepo) { }
    // Inherits GetAll and GetById automatically! Add custom endpoints here if needed.
}