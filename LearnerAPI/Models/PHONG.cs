using System;
using System.Collections.Generic;

namespace LearnerAPI.Models;

public partial class PHONG
{
    public string Maphong { get; set; } = null!;

    public string MaLP { get; set; } = null!;

    public string? TinhTrang { get; set; }

    public int? SoNgayThue { get; set; }

    public string? AnhDaiDien { get; set; }

    public virtual ICollection<ANHCHITIETLOAIPHONG> ANHCHITIETLOAIPHONGs { get; set; } = new List<ANHCHITIETLOAIPHONG>();

    public virtual LOAIPHONG MaLPNavigation { get; set; } = null!;

    public virtual ICollection<PHIEUTHUE> PHIEUTHUEs { get; set; } = new List<PHIEUTHUE>();
}
