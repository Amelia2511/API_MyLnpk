using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class Unit
{
    public string Id { get; set; } = null!;

    public string? NamaUnit { get; set; }

    public string? Instant { get; set; }

    public bool? Status { get; set; }

    public virtual ICollection<PegawaiDinilai> PegawaiDinilais { get; set; } = new List<PegawaiDinilai>();

    public virtual ICollection<Pegawai> Pegawais { get; set; } = new List<Pegawai>();
}
