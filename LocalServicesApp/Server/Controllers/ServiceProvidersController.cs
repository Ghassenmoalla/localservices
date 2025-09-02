using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LocalServicesApp.Server.Data;
using LocalServicesApp.Shared;

namespace LocalServicesApp.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiceProvidersController : ControllerBase
{
    private readonly AppDbContext _context;

    public ServiceProvidersController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/ServiceProviders
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LocalServicesApp.Shared.ServiceProvider>>> GetServiceProviders()
    {
        return await _context.ServiceProviders.ToListAsync();
    }

    // GET: api/ServiceProviders/5
    [HttpGet("{id}")]
    public async Task<ActionResult<LocalServicesApp.Shared.ServiceProvider>> GetServiceProvider(int id)
    {
        var serviceProvider = await _context.ServiceProviders.FindAsync(id);

        if (serviceProvider == null)
        {
            return NotFound();
        }

        return serviceProvider;
    }

    // POST: api/ServiceProviders
    [HttpPost]
    public async Task<ActionResult<LocalServicesApp.Shared.ServiceProvider>> PostServiceProvider(LocalServicesApp.Shared.ServiceProvider serviceProvider)
    {
        _context.ServiceProviders.Add(serviceProvider);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetServiceProvider), new { id = serviceProvider.Id }, serviceProvider);
    }

    // PUT: api/ServiceProviders/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutServiceProvider(int id, LocalServicesApp.Shared.ServiceProvider serviceProvider)
    {
        if (id != serviceProvider.Id)
        {
            return BadRequest();
        }

        _context.Entry(serviceProvider).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ServiceProviderExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // DELETE: api/ServiceProviders/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteServiceProvider(int id)
    {
        var serviceProvider = await _context.ServiceProviders.FindAsync(id);
        if (serviceProvider == null)
        {
            return NotFound();
        }

        _context.ServiceProviders.Remove(serviceProvider);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ServiceProviderExists(int id)
    {
        return _context.ServiceProviders.Any(e => e.Id == id);
    }
} 