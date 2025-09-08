using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class MarkahKeseluruhan
{
    public int IdMarkahKeseluruhan { get; set; }

    public int? IdPenilaian { get; set; }

    public decimal? JumlahMarkah { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public virtual Penilaian? IdPenilaianNavigation { get; set; }
}
