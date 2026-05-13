using System;
using System.Collections.Generic;

namespace YemekSiparisAPI.Models;

public partial class Siparisler
{
    public int SiparisId { get; set; }

    public int? KullaniciId { get; set; }

    public int? RestoranId { get; set; }

    public decimal ToplamTutar { get; set; }

    public string? Durum { get; set; }

    public DateTime? OlusturulmaTarihi { get; set; }

    public virtual Kullanicilar? Kullanici { get; set; }

    public virtual Restoranlar? Restoran { get; set; }

    public virtual ICollection<SiparisDetaylari> SiparisDetaylaris { get; set; } = new List<SiparisDetaylari>();
}
