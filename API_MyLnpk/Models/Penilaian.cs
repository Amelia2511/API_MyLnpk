using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class Penilaian
{
    public int IdPenilaian { get; set; }

    public int? IdSkt { get; set; }

    public int? IdPegawaiPenilai { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public virtual SasaranKerja? IdSktNavigation { get; set; }

    public virtual ICollection<MarkahKeseluruhan> MarkahKeseluruhans { get; set; } = new List<MarkahKeseluruhan>();

    public virtual ICollection<MarkahSoalan> MarkahSoalans { get; set; } = new List<MarkahSoalan>();

    public virtual ICollection<UlasanPenilaian> UlasanPenilaians { get; set; } = new List<UlasanPenilaian>();
}
