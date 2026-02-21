using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models;
using WebAPI.DTOs;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly EcommerceDbContext _context;
        public CountryController(EcommerceDbContext context)
        {
            _context = context;
        }

        // GET: api/Country
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CountryDto>>> GetCountries()
        {
            var countries = await _context.Countries
                .Select(c => new CountryDto { Id = c.Id, Name = c.Name })
                .ToListAsync();
            return Ok(countries);
        }

        // GET: api/Country/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CountryDto>> GetCountry(int id)
        {
            var country = await _context.Countries.FindAsync(id);
            if (country == null)
                return NotFound();
            var dto = new CountryDto { Id = country.Id, Name = country.Name };
            return Ok(dto);
        }

        // POST: api/Country
        [HttpPost]
        public async Task<ActionResult<CountryDto>> PostCountry(CountryCreateDto dto)
        {
            if (await _context.Countries.AnyAsync(c => c.Name == dto.Name))
                return BadRequest("A country with this name already exists.");
            var country = new Country { Name = dto.Name };
            _context.Countries.Add(country);
            await _context.SaveChangesAsync();
            _context.Logs.Add(new Log { Level = "Info", Message = $"Country created: {country.Name} (Id={country.Id})", Timestamp = DateTime.UtcNow });
            await _context.SaveChangesAsync();
            var resultDto = new CountryDto { Id = country.Id, Name = country.Name };
            return CreatedAtAction(nameof(GetCountry), new { id = country.Id }, resultDto);
        }

        // PUT: api/Country/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCountry(int id, CountryCreateDto dto)
        {
            var country = await _context.Countries.FindAsync(id);
            if (country == null)
                return NotFound();
            if (await _context.Countries.AnyAsync(c => c.Name == dto.Name && c.Id != id))
                return BadRequest("A country with this name already exists.");
            country.Name = dto.Name;
            await _context.SaveChangesAsync();
            _context.Logs.Add(new Log { Level = "Info", Message = $"Country updated: {country.Name} (Id={country.Id})", Timestamp = DateTime.UtcNow });
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Country/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCountry(int id)
        {
            var country = await _context.Countries.FindAsync(id);
            if (country == null)
                return NotFound();
            try
            {
                _context.Countries.Remove(country);
                await _context.SaveChangesAsync();
                _context.Logs.Add(new Log { Level = "Info", Message = $"Country deleted: {country.Name} (Id={country.Id})", Timestamp = DateTime.UtcNow });
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return BadRequest("Cannot delete this country because it is used by one or more products.");
            }
            return NoContent();
        }
    }
} 