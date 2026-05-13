using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YemekSiparisAPI.Models;

namespace YemekSiparisAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // DİKKAT: Bu sınıftaki hiçbir işleme giriş yapmadan (Tokensız) erişilemez!
    public class SiparisController : ControllerBase
    {
        private readonly YemekSiparisVtContext _context;

        public SiparisController(YemekSiparisVtContext context)
        {
            _context = context;
        }

        // 1. MÜŞTERİ SİPARİŞ VERİR
        // POST: api/Siparis
        [HttpPost]
        [Authorize(Roles = "Müşteri")] // Sadece müşteriler sipariş verebilir
        public async Task<ActionResult<Siparisler>> SiparisVer(Siparisler siparis)
        {
            // Güvenlik: Müşteri dışarıdan durum gönderse bile biz ezeriz. İlk durum her zaman "Alındı"dır.
            siparis.Durum = "Sipariş Alındı";
            siparis.OlusturulmaTarihi = DateTime.Now;

            _context.Siparislers.Add(siparis);
            await _context.SaveChangesAsync();
            return Ok(siparis);
        }

        // 2. MÜŞTERİ KENDİ GEÇMİŞ SİPARİŞLERİNİ GÖRÜR
        // GET: api/Siparis/musteri/5
        [HttpGet("Müşteri/{kullaniciId}")]
        public IActionResult GetSiparislerByKullanici(int kullaniciId)
        {
            // SQL'den o kullanıcıya ait siparişleri ve detaylarını çekmelisin
            var siparisler = _context.Siparislers
                .Where(s => s.KullaniciId == kullaniciId)
                .OrderByDescending(s => s.OlusturulmaTarihi) // En yeni en üstte
                .ToList();
            return Ok(siparisler);
        }

        // 3. RESTORAN KENDİNE GELEN SİPARİŞLERİ GÖRÜR
        // GET: api/Siparis/restoran/2
        [HttpGet("restoran/{restoranId}")]
        [Authorize(Roles = "Admin,Restoran Sahibi")]
        public async Task<ActionResult<IEnumerable<Siparisler>>> RestoranSiparisleri(int restoranId)
        {
            var siparisler = await _context.Siparislers
                .Where(s => s.RestoranId == restoranId)
                .OrderByDescending(s => s.OlusturulmaTarihi)
                .ToListAsync();

            if (!siparisler.Any()) return NotFound("Bu restorana ait sipariş bulunamadı.");

            return Ok(siparisler);
        }

        // 4. RESTORAN SİPARİŞ DURUMUNU GÜNCELLER (Hazırlanıyor, Yolda, Teslim Edildi)
        // PUT: api/Siparis/10/durum
        [HttpPut("{id}/durum")]
        [Authorize(Roles = "Admin,Restoran Sahibi")]
        public async Task<IActionResult> DurumGuncelle(int id, [FromBody] string yeniDurum)
        {
            var siparis = await _context.Siparislers.FindAsync(id);
            if (siparis == null) return NotFound("Güncellenecek sipariş bulunamadı.");

            siparis.Durum = yeniDurum;
            await _context.SaveChangesAsync();
            return Ok($"Sipariş durumu başarıyla '{yeniDurum}' olarak güncellendi.");
        }
    }
}