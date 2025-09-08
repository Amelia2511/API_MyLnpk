using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class Bahagian
{
    public string IdBahagian { get; set; } = null!;

    public string? NamaBahagian { get; set; }

    public string? Instant { get; set; }

    public bool? Status { get; set; }

    public virtual ICollection<Pegawai> Pegawais { get; set; } = new List<Pegawai>();
}
