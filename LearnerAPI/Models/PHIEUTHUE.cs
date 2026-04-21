using System;
using System.Collections.Generic;

namespace LearnerAPI.Models;

public partial class PHIEUTHUE
{
    public string MaPT { get; set; } = null!;

    public string MaBooking { get; set; } = null!;

    public DateTime? ThoigianlapPT { get; set; }

    public DateTime? Thoigiancheckout { get; set; }

    public DateTime? Thoigiancheckin { get; set; }

    public double? KMPhong { get; set; }

    public string? Maphong { get; set; }

    public string? AnhCCCDKhach1 { get; set; }

    public string? AnhCCCDKhach2 { get; set; }

    public string? AnhCCCDKhach3 { get; set; }

    public string? AnhCCCDKhach4 { get; set; }

    public string? DanhSachKhachO { get; set; }

    public virtual PHIEUDAT MaBookingNavigation { get; set; } = null!;

    public virtual PHONG? MaphongNavigation { get; set; }
}
