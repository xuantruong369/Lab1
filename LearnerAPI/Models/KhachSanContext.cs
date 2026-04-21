using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LearnerAPI.Models;

public partial class KhachSanContext : DbContext
{
    public KhachSanContext(DbContextOptions<KhachSanContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ANHCHITIETLOAIPHONG> ANHCHITIETLOAIPHONGs { get; set; }

    public virtual DbSet<CHITIETPHONGDAT> CHITIETPHONGDATs { get; set; }

    public virtual DbSet<HOADONTT> HOADONTTs { get; set; }

    public virtual DbSet<KHACHHANG> KHACHHANGs { get; set; }

    public virtual DbSet<LOAIPHONG> LOAIPHONGs { get; set; }

    public virtual DbSet<NHANVIEN> NHANVIENs { get; set; }

    public virtual DbSet<PHIEUDAT> PHIEUDATs { get; set; }

    public virtual DbSet<PHIEUTHUE> PHIEUTHUEs { get; set; }

    public virtual DbSet<PHONG> PHONGs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ANHCHITIETLOAIPHONG>(entity =>
        {
            entity.HasKey(e => new { e.MaLP, e.MaAnh }).HasName("pk_ANHCHITIETLOAIPHONG");

            entity.ToTable("ANHCHITIETLOAIPHONG");

            entity.Property(e => e.MaLP)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MaAnh)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.AnhChiTiet)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.MaLPNavigation).WithMany(p => p.ANHCHITIETLOAIPHONGs)
                .HasForeignKey(d => d.MaLP)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ANHCHITIETLOAIPHONG_PHONG");
        });

        modelBuilder.Entity<CHITIETPHONGDAT>(entity =>
        {
            entity.HasKey(e => new { e.MaBooking, e.MaLP }).HasName("PK__CHITIETP__162F4B220431182C");

            entity.ToTable("CHITIETPHONGDAT");

            entity.Property(e => e.MaBooking)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MaLP)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.MaBookingNavigation).WithMany(p => p.CHITIETPHONGDATs)
                .HasForeignKey(d => d.MaBooking)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CHITIETPHONGDAT_PHIEUDAT");

            entity.HasOne(d => d.MaLPNavigation).WithMany(p => p.CHITIETPHONGDATs)
                .HasForeignKey(d => d.MaLP)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CHITIETPHONGDAT_LOAIPHONG");
        });

        modelBuilder.Entity<HOADONTT>(entity =>
        {
            entity.HasKey(e => e.MaHDTT).HasName("PK__HOADONTT__141754EB14B050F4");

            entity.ToTable("HOADONTT");

            entity.Property(e => e.MaHDTT)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Ghichu).HasMaxLength(100);
            entity.Property(e => e.MaBooking)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MaNV)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.NgayLapHD).HasColumnType("datetime");
            entity.Property(e => e.NgayTT).HasColumnType("datetime");
            entity.Property(e => e.PhuongthucTT).HasMaxLength(50);

            entity.HasOne(d => d.MaBookingNavigation).WithMany(p => p.HOADONTTs)
                .HasForeignKey(d => d.MaBooking)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HOADONTT_PHIEUDAT");

            entity.HasOne(d => d.MaNVNavigation).WithMany(p => p.HOADONTTs)
                .HasForeignKey(d => d.MaNV)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HOADONTT_NHANVIEN");
        });

        modelBuilder.Entity<KHACHHANG>(entity =>
        {
            entity.HasKey(e => e.MaKH).HasName("PK__KHACHHAN__2725CF1E1C65C5FF");

            entity.ToTable("KHACHHANG");

            entity.Property(e => e.MaKH)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CCCD).HasMaxLength(12);
            entity.Property(e => e.Diachi).HasMaxLength(50);
            entity.Property(e => e.Dienthoai)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TenKH).HasMaxLength(50);
        });

        modelBuilder.Entity<LOAIPHONG>(entity =>
        {
            entity.HasKey(e => e.MaLP).HasName("PK__LOAIPHON__2725C7777C6A92E5");

            entity.ToTable("LOAIPHONG");

            entity.Property(e => e.MaLP)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.AnhLoaiPhong)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Dongiaphong).HasColumnType("money");
            entity.Property(e => e.Kieuphong).HasMaxLength(50);
        });

        modelBuilder.Entity<NHANVIEN>(entity =>
        {
            entity.HasKey(e => e.MaNV).HasName("PK__NHANVIEN__2725D70AEAB8B7D4");

            entity.ToTable("NHANVIEN");

            entity.Property(e => e.MaNV)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.AnhChanDung)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.ChucVu).HasMaxLength(50);
            entity.Property(e => e.SDT)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.SoCCCD).HasMaxLength(12);
            entity.Property(e => e.TenNV).HasMaxLength(50);
        });

        modelBuilder.Entity<PHIEUDAT>(entity =>
        {
            entity.HasKey(e => e.MaBooking).HasName("PK__PHIEUDAT__745D175523DAE893");

            entity.ToTable("PHIEUDAT");

            entity.Property(e => e.MaBooking)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MaKH)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Phuongthucdatcoc)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Tiendatcoc).HasColumnType("money");

            entity.HasOne(d => d.MaKHNavigation).WithMany(p => p.PHIEUDATs)
                .HasForeignKey(d => d.MaKH)
                .HasConstraintName("FK_PHIEUDAT_KHACHHANG");
        });

        modelBuilder.Entity<PHIEUTHUE>(entity =>
        {
            entity.HasKey(e => e.MaPT).HasName("PK__PHIEUTHU__2725E7F699BCF6F6");

            entity.ToTable("PHIEUTHUE");

            entity.Property(e => e.MaPT)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.AnhCCCDKhach1)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.AnhCCCDKhach2)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.AnhCCCDKhach3)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.AnhCCCDKhach4)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.DanhSachKhachO).HasMaxLength(250);
            entity.Property(e => e.MaBooking)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Maphong)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Thoigiancheckin).HasColumnType("datetime");
            entity.Property(e => e.Thoigiancheckout).HasColumnType("datetime");
            entity.Property(e => e.ThoigianlapPT).HasColumnType("datetime");

            entity.HasOne(d => d.MaBookingNavigation).WithMany(p => p.PHIEUTHUEs)
                .HasForeignKey(d => d.MaBooking)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PHIEUTHUE_PHIEUDAT");

            entity.HasOne(d => d.MaphongNavigation).WithMany(p => p.PHIEUTHUEs)
                .HasForeignKey(d => d.Maphong)
                .HasConstraintName("FK_PHIEUTHUE_PHONG");
        });

        modelBuilder.Entity<PHONG>(entity =>
        {
            entity.HasKey(e => e.Maphong).HasName("PK__PHONG__2C165BDC999D9058");

            entity.ToTable("PHONG");

            entity.Property(e => e.Maphong)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.AnhDaiDien)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.MaLP)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TinhTrang).HasMaxLength(50);

            entity.HasOne(d => d.MaLPNavigation).WithMany(p => p.PHONGs)
                .HasForeignKey(d => d.MaLP)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PHONG_LOAIPHONG");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
