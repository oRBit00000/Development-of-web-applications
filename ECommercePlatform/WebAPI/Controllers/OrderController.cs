using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models;
using WebAPI.DTOs;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly EcommerceDbContext _context;
        public OrderController(EcommerceDbContext context)
        {
            _context = context;
        }

        // GET: api/Order
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrders()
        {
            var orders = await _context.Orders
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    ProductId = o.ProductId,
                    CountryId = o.CountryId,
                    Quantity = o.Quantity,
                    OrderDate = o.OrderDate
                })
                .ToListAsync();
            return Ok(orders);
        }

        // GET: api/Order/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetOrder(int id)
        {
            var o = await _context.Orders.FindAsync(id);
            if (o == null)
                return NotFound();
            var dto = new OrderDto
            {
                Id = o.Id,
                UserId = o.UserId,
                ProductId = o.ProductId,
                CountryId = o.CountryId,
                Quantity = o.Quantity,
                OrderDate = o.OrderDate
            };
            return Ok(dto);
        }

        // POST: api/Order
        [HttpPost]
        public async Task<ActionResult<OrderDto>> PostOrder(OrderCreateDto dto)
        {
            var order = new Order
            {
                UserId = dto.UserId,
                ProductId = dto.ProductId,
                CountryId = dto.CountryId,
                Quantity = dto.Quantity
            };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            _context.Logs.Add(new Log { Level = "Info", Message = $"Order created: Id={order.Id}, UserId={order.UserId}, ProductId={order.ProductId}", Timestamp = DateTime.UtcNow });
            await _context.SaveChangesAsync();
            var resultDto = new OrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                ProductId = order.ProductId,
                CountryId = order.CountryId,
                Quantity = order.Quantity,
                OrderDate = order.OrderDate
            };
            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, resultDto);
        }

        // PUT: api/Order/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrder(int id, OrderCreateDto dto)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();
            order.UserId = dto.UserId;
            order.ProductId = dto.ProductId;
            order.CountryId = dto.CountryId;
            order.Quantity = dto.Quantity;
            await _context.SaveChangesAsync();
            _context.Logs.Add(new Log { Level = "Info", Message = $"Order updated: Id={order.Id}, UserId={order.UserId}, ProductId={order.ProductId}", Timestamp = DateTime.UtcNow });
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Order/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            _context.Logs.Add(new Log { Level = "Info", Message = $"Order deleted: Id={order.Id}, UserId={order.UserId}, ProductId={order.ProductId}", Timestamp = DateTime.UtcNow });
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
} 