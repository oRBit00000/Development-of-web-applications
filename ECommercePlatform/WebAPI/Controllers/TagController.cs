using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models;
using WebAPI.DTOs;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagController : ControllerBase
    {
        private readonly EcommerceDbContext _context;
        public TagController(EcommerceDbContext context)
        {
            _context = context;
        }

        // GET: api/Tag
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TagDto>>> GetTags()
        {
            var tags = await _context.Tags
                .Select(t => new TagDto { Id = t.Id, Name = t.Name })
                .ToListAsync();
            return Ok(tags);
        }

        // GET: api/Tag/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TagDto>> GetTag(int id)
        {
            var tag = await _context.Tags.FindAsync(id);
            if (tag == null)
                return NotFound();
            var dto = new TagDto { Id = tag.Id, Name = tag.Name };
            return Ok(dto);
        }

        // POST: api/Tag
        [HttpPost]
        public async Task<ActionResult<TagDto>> PostTag(TagCreateDto dto)
        {
            if (await _context.Tags.AnyAsync(t => t.Name == dto.Name))
                return BadRequest("A tag with this name already exists.");
            var tag = new Tag { Name = dto.Name };
            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();
            _context.Logs.Add(new Log { Level = "Info", Message = $"Tag created: {tag.Name} (Id={tag.Id})", Timestamp = DateTime.UtcNow });
            await _context.SaveChangesAsync();
            var resultDto = new TagDto { Id = tag.Id, Name = tag.Name };
            return CreatedAtAction(nameof(GetTag), new { id = tag.Id }, resultDto);
        }

        // PUT: api/Tag/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTag(int id, TagCreateDto dto)
        {
            var tag = await _context.Tags.FindAsync(id);
            if (tag == null)
                return NotFound();
            if (await _context.Tags.AnyAsync(t => t.Name == dto.Name && t.Id != id))
                return BadRequest("A tag with this name already exists.");
            tag.Name = dto.Name;
            await _context.SaveChangesAsync();
            _context.Logs.Add(new Log { Level = "Info", Message = $"Tag updated: {tag.Name} (Id={tag.Id})", Timestamp = DateTime.UtcNow });
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Tag/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTag(int id)
        {
            var tag = await _context.Tags.FindAsync(id);
            if (tag == null)
                return NotFound();
            try
            {
                _context.Tags.Remove(tag);
                await _context.SaveChangesAsync();
                _context.Logs.Add(new Log { Level = "Info", Message = $"Tag deleted: {tag.Name} (Id={tag.Id})", Timestamp = DateTime.UtcNow });
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return BadRequest("Cannot delete this tag because it is used by one or more products.");
            }
            return NoContent();
        }
    }
} 