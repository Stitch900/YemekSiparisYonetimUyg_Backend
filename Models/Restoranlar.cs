using System;
using System.Collections.Generic;

namespace YemekSiparisAPI.Models;

public partial class Restoranlar
{
    public int RestoranId { get; set; }

    public int? SahipId { get; set; }

    public string Ad { get; set; } = null!;

    public string? LogoUrl { get; set; }

    public string Adres { get; set; } = null!;

    public decimal? Puan { get; set; }

    public string? Aciklama { get; set; }

    public virtual ICollection<MenuUrunleri> MenuUrunleris { get; set; } = new List<MenuUrunleri>();

    public virtual Kullanicilar? Sahip { get; set; }

    public virtual ICollection<Siparisler> Siparislers { get; set; } = new List<Siparisler>();

    public virtual ICollection<Yorumlar> Yorumlars { get; set; } = new List<Yorumlar>();
}
