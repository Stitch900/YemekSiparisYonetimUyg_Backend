using System;
using System.Collections.Generic;

namespace YemekSiparisAPI.Models;

public partial class MenuUrunleri
{
    public int UrunId { get; set; }

    public int? RestoranId { get; set; }

    public string Ad { get; set; } = null!;

    public decimal Fiyat { get; set; }

    public string? Aciklama { get; set; }

    public int? Stok { get; set; }

    public string? GorselUrl { get; set; }

    public virtual Restoranlar? Restoran { get; set; }

    public virtual ICollection<SiparisDetaylari> SiparisDetaylaris { get; set; } = new List<SiparisDetaylari>();
}
