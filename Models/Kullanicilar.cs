using System;
using System.Collections.Generic;

namespace YemekSiparisAPI.Models;

public partial class Kullanicilar
{
    public int KullaniciId { get; set; }

    public string AdSoyad { get; set; } = null!;

    public string Eposta { get; set; } = null!;

    public string SifreHash { get; set; } = null!;

    public string? Rol { get; set; }

    public virtual ICollection<Restoranlar> Restoranlars { get; set; } = new List<Restoranlar>();

    public virtual ICollection<Siparisler> Siparislers { get; set; } = new List<Siparisler>();

    public virtual ICollection<Yorumlar> Yorumlars { get; set; } = new List<Yorumlar>();
}
