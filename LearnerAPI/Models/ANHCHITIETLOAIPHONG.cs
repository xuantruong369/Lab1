using System;
using System.Collections.Generic;

namespace LearnerAPI.Models;

public partial class ANHCHITIETLOAIPHONG
{
    public string MaLP { get; set; } = null!;

    public string MaAnh { get; set; } = null!;

    public string? AnhChiTiet { get; set; }

    public virtual PHONG MaLPNavigation { get; set; } = null!;
}
