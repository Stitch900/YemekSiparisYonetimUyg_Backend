using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace YemekSiparisAPI.Models;

public partial class YemekSiparisVtContext : DbContext
{
    public YemekSiparisVtContext()
    {
    }

    public YemekSiparisVtContext(DbContextOptions<YemekSiparisVtContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Kullanicilar> Kullanicilars { get; set; }

    public virtual DbSet<MenuUrunleri> MenuUrunleris { get; set; }

    public virtual DbSet<Restoranlar> Restoranlars { get; set; }

    public virtual DbSet<SiparisDetaylari> SiparisDetaylaris { get; set; }

    public virtual DbSet<Siparisler> Siparislers { get; set; }

    public virtual DbSet<Yorumlar> Yorumlars { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=YemekSiparisVT;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kullanicilar>(entity =>
        {
            entity.HasKey(e => e.KullaniciId).HasName("PK__Kullanic__E011F77B652077D1");

            entity.ToTable("Kullanicilar");

            entity.HasIndex(e => e.Eposta, "UQ__Kullanic__03ABA391A112068E").IsUnique();

            entity.Property(e => e.AdSoyad).HasMaxLength(100);
            entity.Property(e => e.Eposta).HasMaxLength(100);
            entity.Property(e => e.Rol)
                .HasMaxLength(20)
                .HasDefaultValue("Müşteri");
        });

        modelBuilder.Entity<MenuUrunleri>(entity =>
        {
            entity.HasKey(e => e.UrunId).HasName("PK__MenuUrun__623D366B733419F1");

            entity.ToTable("MenuUrunleri");

            entity.Property(e => e.Ad).HasMaxLength(100);
            entity.Property(e => e.Fiyat).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Stok).HasDefaultValue(0);

            entity.HasOne(d => d.Restoran).WithMany(p => p.MenuUrunleris)
                .HasForeignKey(d => d.RestoranId)
                .HasConstraintName("FK__MenuUrunl__Resto__3F466844");
        });

        modelBuilder.Entity<Restoranlar>(entity =>
        {
            entity.HasKey(e => e.RestoranId).HasName("PK__Restoran__259AB187BF028493");

            entity.ToTable("Restoranlar");

            entity.Property(e => e.Ad).HasMaxLength(100);
            entity.Property(e => e.Adres).HasMaxLength(255);
            entity.Property(e => e.Puan)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(2, 1)");

            entity.HasOne(d => d.Sahip).WithMany(p => p.Restoranlars)
                .HasForeignKey(d => d.SahipId)
                .HasConstraintName("FK__Restoranl__Sahip__3B75D760");
        });

        modelBuilder.Entity<SiparisDetaylari>(entity =>
        {
            entity.HasKey(e => e.SiparisDetayId).HasName("PK__SiparisD__DA4BDFD20463559A");

            entity.ToTable("SiparisDetaylari");

            entity.Property(e => e.SiparisAniFiyati).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Siparis).WithMany(p => p.SiparisDetaylaris)
                .HasForeignKey(d => d.SiparisId)
                .HasConstraintName("FK__SiparisDe__Sipar__48CFD27E");

            entity.HasOne(d => d.Urun).WithMany(p => p.SiparisDetaylaris)
                .HasForeignKey(d => d.UrunId)
                .HasConstraintName("FK__SiparisDe__UrunI__49C3F6B7");
        });

        modelBuilder.Entity<Siparisler>(entity =>
        {
            entity.HasKey(e => e.SiparisId).HasName("PK__Siparisl__C3F03BFD20CCFF57");

            entity.ToTable("Siparisler");

            entity.Property(e => e.Durum)
                .HasMaxLength(20)
                .HasDefaultValue("hazirlaniyor");
            entity.Property(e => e.OlusturulmaTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ToplamTutar).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Kullanici).WithMany(p => p.Siparislers)
                .HasForeignKey(d => d.KullaniciId)
                .HasConstraintName("FK__Siparisle__Kulla__4316F928");

            entity.HasOne(d => d.Restoran).WithMany(p => p.Siparislers)
                .HasForeignKey(d => d.RestoranId)
                .HasConstraintName("FK__Siparisle__Resto__440B1D61");
        });

        modelBuilder.Entity<Yorumlar>(entity =>
        {
            entity.HasKey(e => e.YorumId).HasName("PK__Yorumlar__F2BE14E870BF5A05");

            entity.ToTable("Yorumlar");

            entity.Property(e => e.Tarih)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Kullanici).WithMany(p => p.Yorumlars)
                .HasForeignKey(d => d.KullaniciId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Yorum_Kullanici");

            entity.HasOne(d => d.Restoran).WithMany(p => p.Yorumlars)
                .HasForeignKey(d => d.RestoranId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Yorum_Restoran");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
