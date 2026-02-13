using backEnd.Data;
using backEnd.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace backEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<products>>> GetProducts()
        {
            return await _context.proc.OrderByDescending(p => p.id).ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<products>> AddProduct([FromBody] products product)
        {
            string cleanCode = product.product_Code?.Replace("-", "") ?? "";

            if (string.IsNullOrEmpty(cleanCode) || !Regex.IsMatch(cleanCode, @"^[A-Z0-9]{16}$"))
            {
                return BadRequest("รหัสสินค้าต้องเป็นตัวเลขหรือตัวอักษรภาษาอังกฤษตัวพิมพ์ใหญ่ 16 หลักเท่านั้น");
            }

            product.product_Code = Regex.Replace(cleanCode, ".{4}", "$0-").TrimEnd('-');
            product.created_At = DateTime.UtcNow;

            _context.proc.Add(product);
            await _context.SaveChangesAsync();

            return Ok(product);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.proc.FindAsync(id);
            if (product == null) return NotFound();

            _context.proc.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
