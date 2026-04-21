using System;
using System.Collections.Generic;

namespace LearnerAPI.Models;

public partial class PHIEUDAT
{
    public string MaBooking { get; set; } = null!;

    public decimal? Tiendatcoc { get; set; }

    public DateOnly? NgayDenDukien { get; set; }

    public DateOnly? NgayDiDuKien { get; set; }

    public string? Phuongthucdatcoc { get; set; }

    public string? MaKH { get; set; }

    public virtual ICollection<CHITIETPHONGDAT> CHITIETPHONGDATs { get; set; } = new List<CHITIETPHONGDAT>();

    public virtual ICollection<HOADONTT> HOADONTTs { get; set; } = new List<HOADONTT>();

    public virtual KHACHHANG? MaKHNavigation { get; set; }

    public virtual ICollection<PHIEUTHUE> PHIEUTHUEs { get; set; } = new List<PHIEUTHUE>();
}
