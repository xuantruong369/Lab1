using System;
using System.Collections.Generic;

namespace LearnerAPI.Models;

public partial class CHITIETPHONGDAT
{
    public string MaBooking { get; set; } = null!;

    public int SLPhong { get; set; }

    public string MaLP { get; set; } = null!;

    public virtual PHIEUDAT MaBookingNavigation { get; set; } = null!;

    public virtual LOAIPHONG MaLPNavigation { get; set; } = null!;
}
