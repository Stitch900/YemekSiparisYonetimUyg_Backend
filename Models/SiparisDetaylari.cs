using System;
using System.Collections.Generic;

namespace YemekSiparisAPI.Models;

public partial class SiparisDetaylari
{
    public int SiparisDetayId { get; set; }

    public int? SiparisId { get; set; }

    public int? UrunId { get; set; }

    public int Miktar { get; set; }

    public decimal SiparisAniFiyati { get; set; }

    public virtual Siparisler? Siparis { get; set; }

    public virtual MenuUrunleri? Urun { get; set; }
}
