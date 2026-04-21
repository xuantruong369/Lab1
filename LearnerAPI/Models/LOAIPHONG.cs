using System;
using System.Collections.Generic;

namespace LearnerAPI.Models;

public partial class LOAIPHONG
{
    public string MaLP { get; set; } = null!;

    public string? Kieuphong { get; set; }

    public double Dientich { get; set; }

    public decimal Dongiaphong { get; set; }

    public string? AnhLoaiPhong { get; set; }

    public virtual ICollection<CHITIETPHONGDAT> CHITIETPHONGDATs { get; set; } = new List<CHITIETPHONGDAT>();

    public virtual ICollection<PHONG> PHONGs { get; set; } = new List<PHONG>();
}
