using System;
using System.Collections.Generic;

namespace LearnerAPI.Models;

public partial class NHANVIEN
{
    public string MaNV { get; set; } = null!;

    public string? TenNV { get; set; }

    public string? SoCCCD { get; set; }

    public string? SDT { get; set; }

    public DateOnly? NgaySinh { get; set; }

    public bool? Gioitinh { get; set; }

    public string? ChucVu { get; set; }

    public string? AnhChanDung { get; set; }

    public virtual ICollection<HOADONTT> HOADONTTs { get; set; } = new List<HOADONTT>();
}
