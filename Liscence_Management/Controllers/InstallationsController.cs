using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Slms.Api.Data;
using Slms.Api.Models;

namespace Slms.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InstallationsController : ControllerBase
    {
        private readonly SlmsContext _context;

        public InstallationsController(SlmsContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Installation>>> GetInstallations()
        {
            return await _context.Installations
                .Include(i => i.Device)
                .Include(i => i.License)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Installation>> PostInstallation(Installation installation)
        {
            _context.Installations.Add(installation);

            if (installation.LicenseId.HasValue)
            {
                var license = await _context.Licenses.FindAsync(installation.LicenseId.Value);
                if (license != null)
                {
                    license.Assigned += 1;
                }
            }

            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetInstallations), new { id = installation.InstallationId }, installation);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInstallation(int id)
        {
            var inst = await _context.Installations.FindAsync(id);
            if (inst == null)
                return NotFound();

            if (inst.LicenseId.HasValue)
            {
                var license = await _context.Licenses.FindAsync(inst.LicenseId.Value);
                if (license != null && license.Assigned > 0)
                {
                    license.Assigned -= 1;
                }
            }

            _context.Installations.Remove(inst);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
