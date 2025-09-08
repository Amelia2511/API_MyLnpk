using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class UlasanPenilaian
{
    public int IdUlasanPenilaian { get; set; }

    public int? IdPenilaian { get; set; }

    public string? Ulasan { get; set; }

    public int? TempohPengawasan { get; set; }

    public DateTime? TarikhSahUlasan { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public virtual Penilaian? IdPenilaianNavigation { get; set; }
}
