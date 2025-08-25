using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class JenisPeranan
{
    public int Id { get; set; }

    public string? Kod { get; set; }

    public string? Nama { get; set; }

    public bool? Status { get; set; }

    public virtual ICollection<MarkahPenilaian> MarkahPenilaians { get; set; } = new List<MarkahPenilaian>();
}
