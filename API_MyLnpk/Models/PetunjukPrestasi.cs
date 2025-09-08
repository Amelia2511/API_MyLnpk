using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class PetunjukPrestasi
{
    public int IdPprestasi { get; set; }

    public int? IdAktiviti { get; set; }

    public int? JenisPetunjuk { get; set; }

    public string? Keterangan { get; set; }

    public int? SasaranKerja { get; set; }

    public int? PencapaianSebenar { get; set; }

    public string? Ulasan { get; set; }

    public virtual Aktiviti? IdAktivitiNavigation { get; set; }

    public virtual JenisPetunjuk? JenisPetunjukNavigation { get; set; }
}
