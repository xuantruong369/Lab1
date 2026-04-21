using System;
using System.Collections.Generic;

namespace LearnerAPI.Models;

public partial class HOADONTT
{
    public string MaHDTT { get; set; } = null!;

    public string MaBooking { get; set; } = null!;

    public DateTime? NgayTT { get; set; }

    public DateTime? NgayLapHD { get; set; }

    public string PhuongthucTT { get; set; } = null!;

    public string MaNV { get; set; } = null!;

    public string? Ghichu { get; set; }

    public virtual PHIEUDAT MaBookingNavigation { get; set; } = null!;

    public virtual NHANVIEN MaNVNavigation { get; set; } = null!;
}
