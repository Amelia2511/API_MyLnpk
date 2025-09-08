using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class Lampiran
{
    public int IdLampiran { get; set; }

    public int? IdAktiviti { get; set; }

    public string? NamaFail { get; set; }

    public string? FailPath { get; set; }

    public DateTime? UploadDate { get; set; }

    public virtual Aktiviti? IdAktivitiNavigation { get; set; }
}
