using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class Kontrak
{
    public int IdKontrak { get; set; }

    public int? IdPyd { get; set; }

    public DateOnly? TarikhMulaKontrak { get; set; }

    public DateOnly? TarikhAkhirKontrak { get; set; }

    public int? Tahun { get; set; }

    public bool? IsActive { get; set; }

    public virtual PegawaiDinilai? IdPydNavigation { get; set; }
}
