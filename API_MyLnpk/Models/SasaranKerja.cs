using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class SasaranKerja
{
    public int IdSkt { get; set; }

    public int? IdPyd { get; set; }

    public int? IdStatus { get; set; }

    public int? IdkategoriPenilaian { get; set; }

    public int? IdPpp { get; set; }

    public int? IdPpk { get; set; }

    public int? TahunPenilaian { get; set; }

    public DateTime? TarikhHantar { get; set; }

    public DateTime? TarikhSah { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public virtual ICollection<Aktiviti> Aktivitis { get; set; } = new List<Aktiviti>();

    public virtual PegawaiDinilai? IdPydNavigation { get; set; }

    public virtual StatusPenilaian? IdStatusNavigation { get; set; }

    public virtual KategoriPenilaian? IdkategoriPenilaianNavigation { get; set; }

    public virtual ICollection<Penilaian> Penilaians { get; set; } = new List<Penilaian>();

    public virtual ICollection<Puratum> Purata { get; set; } = new List<Puratum>();
}
