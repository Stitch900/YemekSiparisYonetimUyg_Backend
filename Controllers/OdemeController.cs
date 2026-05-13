using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YemekSiparisAPI.Models;

namespace YemekSiparisAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OdemeController : ControllerBase
    {
        [HttpPost("isle")]
        public IActionResult OdemeYap([FromBody] OdemeTalebi talep)
        {
            // 1. KART NUMARASI KONTROLÜ
            if (string.IsNullOrWhiteSpace(talep.KartNumarasi) || talep.KartNumarasi.Length != 16)
            {
                return BadRequest(new { durum = "başarısız", mesaj = "Geçersiz kart numarası. Tam 16 hane girmelisiniz." });
            }

            // 2. SON KULLANMA TARİHİ KONTROLÜ (YENİ EKLENDİ)
            // Tarih boş mu veya "12/26" gibi 5 karakter (AA/YY) formatında değil mi diye bakıyoruz
            if (string.IsNullOrWhiteSpace(talep.SonKullanmaTarihi) || talep.SonKullanmaTarihi.Length != 5 || !talep.SonKullanmaTarihi.Contains("/"))
            {
                return BadRequest(new { durum = "başarısız", mesaj = "Son kullanma tarihi AA/YY formatında olmalıdır (Örn: 12/26)." });
            }

            // 3. CVV KONTROLÜ
            if (string.IsNullOrWhiteSpace(talep.Cvv) || talep.Cvv.Length != 3)
            {
                return BadRequest(new { durum = "başarısız", mesaj = "CVV 3 haneli olmalıdır." });
            }

            // 4. RET SİMÜLASYONU (Bakiye yetersiz testi)
            if (talep.KartNumarasi.EndsWith("0000"))
            {
                return Ok(new { durum = "başarısız", mesaj = "Bakiye yetersiz veya kart banka tarafından reddedildi." });
            }

            // 5. BAŞARILI SİMÜLASYON
            return Ok(new { durum = "ödendi", mesaj = "Ödeme işlemi başarıyla tamamlandı.", cekilenTutar = talep.Tutar });
        }
    }

    public class OdemeTalebi
    {
        public string KartNumarasi { get; set; } = string.Empty;
        public string SonKullanmaTarihi { get; set; } = string.Empty;
        public string Cvv { get; set; } = string.Empty;
        public decimal Tutar { get; set; }
    }
}