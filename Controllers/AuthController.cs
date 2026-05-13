using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using YemekSiparisAPI.Models; // Kendi proje adınla kontrol et

namespace YemekSiparisAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly YemekSiparisVtContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(YemekSiparisVtContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // 1. KAYIT OLMA (REGISTER)
        [HttpPost("kayit")]
        public async Task<IActionResult> Kayit([FromBody] KullaniciKayitVTN request)
        {
            if (await _context.Kullanicilars.AnyAsync(u => u.Eposta == request.Eposta))
                return BadRequest("Bu e-posta zaten kullanımda.");

            // Flutter'dan gelen şifreyi (SifreHash değişkeniyle yollamıştık) şifreliyoruz
            string sifreHash = BCrypt.Net.BCrypt.HashPassword(request.SifreHash);

            var yeniKullanici = new Kullanicilar
            {
                AdSoyad = request.AdSoyad,
                Eposta = request.Eposta,
                SifreHash = sifreHash,
                // KRİTİK DÜZELTME: Flutter'dan rol gelmezse varsayılan 'customer' yap, gelirse onu kullan.
                Rol = string.IsNullOrWhiteSpace(request.Rol) ? "customer" : request.Rol
            };

            _context.Kullanicilars.Add(yeniKullanici);
            await _context.SaveChangesAsync();

            return Ok(new { mesaj = "Kayıt başarıyla tamamlandı." });
        }

        // 2. GİRİŞ YAPMA (LOGIN)
        [HttpPost("giris")]
        public async Task<IActionResult> Giris([FromBody] KullaniciGirisVTN request)
        {
            var kullanici = await _context.Kullanicilars
                .FirstOrDefaultAsync(u => u.Eposta == request.Eposta);

            if (kullanici == null)
                return Unauthorized(new { mesaj = "E-posta veya şifre hatalı." });

            bool sifreDogruMu = BCrypt.Net.BCrypt.Verify(request.Sifre, kullanici.SifreHash);
            if (!sifreDogruMu)
                return Unauthorized(new { mesaj = "E-posta veya şifre hatalı." });

            string token = TokenOlustur(kullanici);

            return Ok(new
            {
                token = token,
                id = kullanici.KullaniciId,
                adSoyad = kullanici.AdSoyad,
                eposta = kullanici.Eposta,
                rol = kullanici.Rol
            });
        }

        // 3. E-POSTA İLE ŞİFRE SIFIRLAMA 
        [HttpPost("sifre-sifirla")]
        public async Task<IActionResult> SifreSifirla([FromBody] SifreSifirlamaTalebi talep)
        {
            var kullanici = await _context.Kullanicilars.FirstOrDefaultAsync(k => k.Eposta == talep.Email);

            if (kullanici == null)
                return NotFound(new { durum = "hata", mesaj = "Bu e-posta adresiyle kayıtlı bir kullanıcı bulunamadı." });

            if (string.IsNullOrWhiteSpace(talep.YeniSifre) || talep.YeniSifre.Length < 6)
                return BadRequest(new { durum = "hata", mesaj = "Yeni şifre en az 6 karakter olmalıdır." });

            kullanici.SifreHash = BCrypt.Net.BCrypt.HashPassword(talep.YeniSifre);
            await _context.SaveChangesAsync();

            return Ok(new { durum = "basarılı", mesaj = "Şifreniz başarıyla sıfırlandı." });
        }

        // 4. KULLANICI BİLGİLERİNİ GÜNCELLEME
        [HttpPut("guncelle/{id}")]
        public async Task<IActionResult> BilgileriGuncelle(int id, [FromBody] KullaniciGuncelleModel model)
        {
            var kullanici = await _context.Kullanicilars.FindAsync(id);
            if (kullanici == null) return NotFound("Kullanıcı bulunamadı.");

            kullanici.AdSoyad = model.AdSoyad;
            kullanici.Eposta = model.Eposta;

            await _context.SaveChangesAsync();
            return Ok(new { mesaj = "Bilgiler başarıyla güncellendi." });
        }

        // 5. UYGULAMA İÇİNDEN ŞİFRE DEĞİŞTİRME
        [HttpPost("sifre-degistir")]
        public async Task<IActionResult> SifreDegistir([FromBody] SifreDegistirModel model)
        {
            var kullanici = await _context.Kullanicilars.FindAsync(model.KullaniciId);
            if (kullanici == null) return NotFound("Kullanıcı bulunamadı.");

            if (!BCrypt.Net.BCrypt.Verify(model.EskiSifre, kullanici.SifreHash))
                return BadRequest("Eski şifreniz hatalı.");

            kullanici.SifreHash = BCrypt.Net.BCrypt.HashPassword(model.YeniSifre);
            await _context.SaveChangesAsync();

            return Ok(new { mesaj = "Şifre başarıyla güncellendi." });
        }

        // ================= YARDIMCI METOTLAR VE MODELLER =================

        private string TokenOlustur(Kullanicilar kullanici)
        {
            var anahtar = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetSection("Jwt:Key").Value));
            var credentials = new SigningCredentials(anahtar, SecurityAlgorithms.HmacSha256Signature);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, kullanici.KullaniciId.ToString()),
                new Claim(ClaimTypes.Email, kullanici.Eposta),
                new Claim(ClaimTypes.Role, kullanici.Rol ?? "customer")
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(1),
                SigningCredentials = credentials,
                Issuer = _configuration.GetSection("Jwt:Issuer").Value,
                Audience = _configuration.GetSection("Jwt:Audience").Value
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }

        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok("API çalışıyor");
        }

        // Flutter ile uyumlu çalışması için DTO (Data Transfer Object) Modelleri
        public class KullaniciKayitVTN
        {
            public string AdSoyad { get; set; } = string.Empty;
            public string Eposta { get; set; } = string.Empty;
            public string SifreHash { get; set; } = string.Empty; // Flutter'dan bu isimle geliyor
            public string Rol { get; set; } = string.Empty; // Flutter dropdown'ından gelen rol
        }

        public class KullaniciGirisVTN
        {
            public string Eposta { get; set; } = string.Empty;
            public string Sifre { get; set; } = string.Empty;
        }

        public class SifreSifirlamaTalebi
        {
            public string Email { get; set; } = string.Empty;
            public string YeniSifre { get; set; } = string.Empty;
        }

        public class KullaniciGuncelleModel
        {
            public string AdSoyad { get; set; } = string.Empty;
            public string Eposta { get; set; } = string.Empty;
        }

        public class SifreDegistirModel
        {
            public int KullaniciId { get; set; }
            public string EskiSifre { get; set; } = string.Empty;
            public string YeniSifre { get; set; } = string.Empty;
        }
    }
}