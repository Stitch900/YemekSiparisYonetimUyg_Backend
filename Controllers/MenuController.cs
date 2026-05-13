using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YemekSiparisAPI.Models;

namespace YemekSiparisAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {
        private readonly YemekSiparisVtContext _context;

        // Dışarıdan gelen bağlantıyı içeriye alıyoruz
        public MenuController(YemekSiparisVtContext context)
        {
            _context = context;
        }

        // --- CRUD İŞLEMLERİ ---

        // 1. BELİRLİ BİR RESTORANIN TÜM MENÜSÜNÜ GETİR (Uygulamada restorana tıklanınca bu çalışacak)
        // GET: api/Menu/restoran/2
        [HttpGet("restoran/{restoranId}")]
        public async Task<ActionResult<IEnumerable<MenuUrunleri>>> GetMenu(int restoranId)
        {
            var menu = await _context.MenuUrunleris
                .Where(m => m.RestoranId == restoranId)
                .ToListAsync();

            if (!menu.Any())
            {
                return NotFound("Bu restorana ait menü bulunamadı.");
            }

            return Ok(menu);
        }

        // 2. YEMEK İSMİYLE ARAMA YAP (Tüm sistemde lahmacun ara)
        // GET: api/Menu/ara?yemekAdi=lahmacun
        [HttpGet("ara")]
        public async Task<ActionResult<IEnumerable<MenuUrunleri>>> YemekAra([FromQuery] string yemekAdi)
        {
            if (string.IsNullOrWhiteSpace(yemekAdi))
            {
                return BadRequest("Lütfen aranacak bir yemek adı girin.");
            }

            var sonuc = await _context.MenuUrunleris
                .Where(u => u.Ad.Contains(yemekAdi))
                .ToListAsync();

            if (!sonuc.Any())
            {
                return NotFound("Aradığınız isimde bir ürün bulunamadı.");
            }

            return Ok(sonuc);
        }

        // 3. TEK BİR ÜRÜN DETAYI GETİR (Post işleminin hatasız dönmesi için gerekli)
        // GET: api/Menu/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MenuUrunleri>> GetUrun(int id)
        {
            var urun = await _context.MenuUrunleris.FindAsync(id);
            if (urun == null) return NotFound("Ürün bulunamadı.");
            return urun;
        }

        // 4. YENİ ÜRÜN EKLE 
        // POST: api/Menu
        [HttpPost]
        [Authorize(Roles = "Admin,Restoran Sahibi")]
        public async Task<ActionResult<MenuUrunleri>> PostUrun(MenuUrunleri urun)
        {
            _context.MenuUrunleris.Add(urun);
            await _context.SaveChangesAsync();

            // Ürün eklendikten sonra GetUrun metoduna yönlendirerek oluşturulan nesneyi döndürür
            return CreatedAtAction(nameof(GetUrun), new { id = urun.UrunId }, urun);
        }

        // 5. ÜRÜN GÜNCELLE
        // PUT: api/Menu/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Restoran Sahibi")]
        public async Task<IActionResult> PutUrun(int id, MenuUrunleri urun)
        {
            if (id != urun.UrunId) return BadRequest("ID uyuşmazlığı.");
            _context.Entry(urun).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok("Ürün güncellendi.");
        }

        // 6. ÜRÜN SİL 
        // DELETE: api/Menu/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Restoran Sahibi")]
        public async Task<IActionResult> DeleteUrun(int id)
        {
            var urun = await _context.MenuUrunleris.FindAsync(id);
            if (urun == null) return NotFound("Silinecek ürün bulunamadı.");

            _context.MenuUrunleris.Remove(urun);
            await _context.SaveChangesAsync();
            return Ok("Ürün kaldırıldı.");
        }
    }
}