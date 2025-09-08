using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class KategoriPenilaian
{
    public int IdKategori { get; set; }

    public string? Kategori { get; set; }

    public bool? Status { get; set; }

    public virtual ICollection<SasaranKerja> SasaranKerjas { get; set; } = new List<SasaranKerja>();
}
