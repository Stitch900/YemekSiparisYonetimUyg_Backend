using System;
using System.Collections.Generic;

namespace YemekSiparisAPI.Models;

public partial class Yorumlar
{
    public int YorumId { get; set; }

    public int KullaniciId { get; set; }

    public int RestoranId { get; set; }

    public int Puan { get; set; }

    public string? Metin { get; set; }

    public DateTime? Tarih { get; set; }

    // NULLABLE YAP
    public virtual Kullanicilar? Kullanici { get; set; }

    public virtual Restoranlar? Restoran { get; set; }
}