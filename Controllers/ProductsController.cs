using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductAPI.Data;
using ProductAPI.Models;

namespace ProductAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .ToListAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return NotFound(new { message = $"Product with ID {id} not found." });

            return Ok(product);
        }

        [HttpPost]
        public async Task<ActionResult<Product>> Create(Product product)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == product.CategoryId);
            if (!categoryExists)
                return BadRequest(new { message = $"Category with ID {product.CategoryId} does not exist." });

            bool supplierExists = await _context.Suppliers.AnyAsync(s => s.SupplierId == product.SupplierId);
            if (!supplierExists)
                return BadRequest(new { message = $"Supplier with ID {product.SupplierId} does not exist." });

            product.CreatedAt = DateTime.UtcNow;
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = product.ProductId }, product);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Product product)
        {
            if (id != product.ProductId)
                return BadRequest(new { message = "ID mismatch." });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == product.CategoryId);
            if (!categoryExists)
                return BadRequest(new { message = $"Category with ID {product.CategoryId} does not exist." });

            bool supplierExists = await _context.Suppliers.AnyAsync(s => s.SupplierId == product.SupplierId);
            if (!supplierExists)
                return BadRequest(new { message = $"Supplier with ID {product.SupplierId} does not exist." });

            _context.Entry(product).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Products.Any(p => p.ProductId == id))
                    return NotFound(new { message = $"Product with ID {id} not found." });
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound(new { message = $"Product with ID {id} not found." });

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Product '{product.Name}' deleted successfully." });
        }
    }
}
