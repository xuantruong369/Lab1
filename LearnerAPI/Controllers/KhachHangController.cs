using System.Threading.Tasks;
using LearnerAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LearnerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KhachHangController : ControllerBase
    {
        private readonly KhachSanContext _context;
        public KhachHangController(KhachSanContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<KHACHHANG>>> GetKhachHangs()
        {
            if (_context.KHACHHANGs == null)
            {
                return NotFound();
            }
            return await _context.KHACHHANGs.ToListAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<KHACHHANG>> GetKhachHang(string id)
        {
            if (_context.KHACHHANGs == null)
            {
                return NotFound();
            }
            var khachHang = await _context.KHACHHANGs.FindAsync(id);
            if (khachHang == null)
            {
                return NotFound();
            }
            return khachHang;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutKhachHang(string id, KHACHHANG khachHang)
        {
            if (id != khachHang.MaKH)
            {
                return BadRequest();
            }
            _context.Entry(khachHang).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!KhachHangExists(id))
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

        [HttpPost]
        public async Task<ActionResult<KHACHHANG>> PostKhachHang(KHACHHANG khachHang)
        {
            if (_context.KHACHHANGs == null)
            {
                return Problem("Entity set KhachHangContext.KHACHHANGS' is null.");
            }
            _context.KHACHHANGs.Add(khachHang);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetKhachHang", new { id = khachHang.MaKH }, khachHang);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteKhachHang(string id)
        {
            if (_context.KHACHHANGs == null)
            {
                return NotFound();
            }
            var khachHang = await _context.KHACHHANGs.FindAsync(id);
            if (khachHang == null)
            {
                return NotFound();
            }

            _context.KHACHHANGs.Remove(khachHang);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        private bool KhachHangExists(string id)
        {
            return (_context.KHACHHANGs?.Any(e => e.MaKH == id)).GetValueOrDefault();
        }

    }
}