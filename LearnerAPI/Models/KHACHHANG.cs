using System;
using System.Collections.Generic;

namespace LearnerAPI.Models;

public partial class KHACHHANG
{
    public string MaKH { get; set; } = null!;

    public string TenKH { get; set; } = null!;

    public string Diachi { get; set; } = null!;

    public string Dienthoai { get; set; } = null!;

    public string? CCCD { get; set; }

    public bool? Gioitinh { get; set; }

    public DateOnly? NgaySinh { get; set; }

    public virtual ICollection<PHIEUDAT> PHIEUDATs { get; set; } = new List<PHIEUDAT>();
}
