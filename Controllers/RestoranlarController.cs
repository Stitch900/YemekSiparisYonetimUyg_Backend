using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YemekSiparisAPI.Models;


namespace YemekSiparisAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestoranlarController : ControllerBase
    {
        // VT harfleri büyük olmalı
        private readonly YemekSiparisVtContext _context;

        public RestoranlarController(YemekSiparisVtContext context)
        {
            _context = context;
        }

        // 1. TÜM RESTORANLARI LİSTELE (Herkes Görebilir)
        // GET: api/Restoranlar
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Restoranlar>>> GetRestoranlar()
        {
            return await _context.Restoranlars.ToListAsync();
        }

        // 2. İSİM İLE ARAMA YAP (Herkes Görebilir)
        // GET: api/Restoranlar/ara?ad=kebap
        [HttpGet("ara")]
        public async Task<ActionResult<IEnumerable<Restoranlar>>> RestoranAra([FromQuery] string ad)
        {
            if (string.IsNullOrWhiteSpace(ad))
            {
                return BadRequest("Lütfen aranacak bir kelime girin.");
            }

            // Veritabanında ismin içinde kullanıcının yazdığı kelime geçiyor mu diye bakar
            var sonuclar = await _context.Restoranlars
                .Where(r => r.Ad.Contains(ad))
                .ToListAsync();

            if (!sonuclar.Any())
            {
                return NotFound("Aradığınız isimde bir restoran bulunamadı.");
            }

            return Ok(sonuclar);
        }

        // 3. TEK BİR RESTORAN DETAYI (Bunu silmemen lazım, Post metodu buna ihtiyaç duyar)
        // GET: api/Restoranlar/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Restoranlar>> GetRestoran(int id)
        {
            var restoran = await _context.Restoranlars.FindAsync(id);
            if (restoran == null) return NotFound("Restoran bulunamadı.");
            return restoran;
        }

        // 4. YENİ RESTORAN EKLE (Sadaece admin ve sahip)
        // POST: api/Restoranlar
        [HttpPost]
        [Authorize(Roles = "Admin,Restoran Sahibi")] // BOŞLUK YOK!
        public async Task<ActionResult<Restoranlar>> PostRestoran(Restoranlar restoran)
        {
            _context.Restoranlars.Add(restoran);
            await _context.SaveChangesAsync();

            // GetRestoran metodu artık yukarıda olduğu için hatasız çalışacak
            return CreatedAtAction(nameof(GetRestoran), new { id = restoran.RestoranId }, restoran);
        }

        // 5. RESTORAN GÜNCELLE
        // PUT: api/Restoranlar/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Restoran Sahibi")] // BOŞLUK YOK!
        public async Task<IActionResult> PutRestoran(int id, Restoranlar restoran)
        {
            if (id != restoran.RestoranId) return BadRequest("ID uyuşmazlığı.");
            _context.Entry(restoran).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok("Güncellendi");
        }

        // 6. RESTORAN SİL
        // DELETE: api/Restoranlar/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Restoran Sahibi")] // BOŞLUK YOK!
        public async Task<IActionResult> DeleteRestoran(int id)
        {
            var restoran = await _context.Restoranlars.FindAsync(id);
            if (restoran == null) return NotFound("Silinecek restoran bulunamadı.");

            _context.Restoranlars.Remove(restoran);
            await _context.SaveChangesAsync();
            return Ok("Silindi");
        }
    }
}