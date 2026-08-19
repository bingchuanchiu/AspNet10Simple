
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AspNet10Simple.Models;
using System.Linq;

[Route("api/EfUserCRUDBase")]
public class EfUserCRUDBaseController : BaseCrudController<EfUser>
{
    public EfUserCRUDBaseController(IRepository<EfUser> EfUserRepo) : base(EfUserRepo) { }
    // Inherits GetAll and GetById automatically! Add custom endpoints here if needed.
}