using Microsoft.AspNetCore.Mvc;
/*
 * THIS SEEMS TO WORK TO MINIMIZE THE CRUD CONTROLLER VERSIONS. 
    -TESTED: HTTPGET
    -TESTED: GTTPGET{id}
 */
[Route("api/[controller]")]
[ApiController]
public abstract class BaseCrudController<T> : ControllerBase where T : class
{
    protected readonly IRepository<T> _repository;

    protected BaseCrudController(IRepository<T> repository) => _repository = repository;

    [HttpGet]
    public virtual async Task<IActionResult> GetAll() => Ok(await _repository.GetAllAsync());

    [HttpGet("{id}")]
    public virtual async Task<IActionResult> GetById(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity == null ? NotFound() : Ok(entity);
    }
}