using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class PurataHistory
{
    public int IdHistory { get; set; }

    public int? MarkahPurata { get; set; }

    public int? PurataTambahan { get; set; }

    public int? PurataDiguna { get; set; }

    public string? Remark { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public virtual ICollection<Puratum> Purata { get; set; } = new List<Puratum>();
}
