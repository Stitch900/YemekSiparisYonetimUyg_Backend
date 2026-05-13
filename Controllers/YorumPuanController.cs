using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YemekSiparisAPI.Models;

namespace YemekSiparisAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class YorumlarController : ControllerBase
    {
        private readonly YemekSiparisVtContext _context;

        public YorumlarController(YemekSiparisVtContext context)
        {
            _context = context;
        }

        // 1. RESTORANA GÖRE YORUMLARI GETİR (Herkes okuyabilir)
        // GET: api/Yorumlar/restoran/2
        [HttpGet("restoran/{restoranId}")]
        public async Task<ActionResult<IEnumerable<Yorumlar>>> GetRestoranYorumlari(int restoranId)
        {
            var yorumlar = await _context.Yorumlars
    .Include(y => y.Kullanici)
    .Where(y => y.RestoranId == restoranId)
    .OrderByDescending(y => y.Tarih)
    .Select(y => new
    {
        y.YorumId,
        y.Metin,
        y.Puan,
        y.Tarih,
        KullaniciAdi = y.Kullanici.AdSoyad
    })
    .ToListAsync();

            if (!yorumlar.Any()) return NotFound("Bu restorana henüz yorum yapılmamış.");

            return Ok(yorumlar);
        }

        // 2. YENİ YORUM VE PUAN EKLE
        // POST: api/Yorumlar
        [HttpPost]
        [Authorize(Roles = "Müşteri")]
        public async Task<ActionResult<Yorumlar>> PostYorum(Yorumlar yorum)
        {
            if (yorum.Puan < 1 || yorum.Puan > 5)
            {
                return BadRequest("Puan 1 ile 5 arasında olmalıdır.");
            }

            yorum.Tarih = DateTime.Now;

            _context.Yorumlars.Add(yorum);

            await _context.SaveChangesAsync();

            return Ok(yorum);
        }

        // 3. KULLANICININ KENDİ YORUMUNU SİLMESİ (Opsiyonel ama şık durur)
        // DELETE: api/Yorumlar/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Müşteri")]
        public async Task<IActionResult> DeleteYorum(int id)
        {
            var yorum = await _context.Yorumlars.FindAsync(id);
            if (yorum == null) return NotFound();

            _context.Yorumlars.Remove(yorum);
            await _context.SaveChangesAsync();
            return Ok("Yorum silindi.");
        }

        // GET: api/Yorumlar/restoran/2/ortalama
        [HttpGet("restoran/{restoranId}/ortalama")]
        public async Task<ActionResult<double>> GetPuanOrtalamasi(int restoranId)
        {
            var yorumlar = await _context.Yorumlars
                .Where(y => y.RestoranId == restoranId)
                .ToListAsync();

            if (!yorumlar.Any()) return Ok(0.0);

            double ortalama = yorumlar.Average(y => y.Puan);
            return Ok(Math.Round(ortalama, 1));
        }
    }
}