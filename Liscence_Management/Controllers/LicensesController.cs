using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Slms.Api.Data;
using Slms.Api.Models;

namespace Slms.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LicensesController : ControllerBase
    {
        private readonly SlmsContext _context;

        public LicensesController(SlmsContext context)
        {
            _context = context;
        }

        // GET: api/licenses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<License>>> GetLicenses(
            [FromQuery] string? vendor,
            [FromQuery] string? licenseType,
            [FromQuery] DateTime? expiryBefore)
        {
            var query = _context.Licenses.AsQueryable();

            if (!string.IsNullOrWhiteSpace(vendor))
                query = query.Where(l => l.Vendor.Contains(vendor));

            if (!string.IsNullOrWhiteSpace(licenseType))
                query = query.Where(l => l.LicenseType == licenseType);

            if (expiryBefore.HasValue)
                query = query.Where(l => l.ExpiryDate != null && l.ExpiryDate < expiryBefore);

            return await query.OrderBy(l => l.ProductName).ToListAsync();
        }

        // GET: api/licenses/5
        [HttpGet("{id}")]
        public async Task<ActionResult<License>> GetLicense(int id)
        {
            var license = await _context.Licenses.FindAsync(id);
            if (license == null)
                return NotFound();
            return license;
        }

        // POST: api/licenses
        [HttpPost]
        public async Task<ActionResult<License>> PostLicense(License license)
        {
            _context.Licenses.Add(license);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetLicense), new { id = license.LicenseId }, license);
        }

        // PUT: api/licenses/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLicense(int id, License license)
        {
            if (id != license.LicenseId)
                return BadRequest();

            _context.Entry(license).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Licenses.Any(e => e.LicenseId == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/licenses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLicense(int id)
        {
            var license = await _context.Licenses.FindAsync(id);
            if (license == null)
                return NotFound();

            _context.Licenses.Remove(license);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
