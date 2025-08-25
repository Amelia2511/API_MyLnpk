using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class Criterion
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public string? Instant { get; set; }

    public bool? Status { get; set; }

    public virtual ICollection<MarkahPenilaian> MarkahPenilaians { get; set; } = new List<MarkahPenilaian>();

    public virtual ICollection<RefCriterion> RefCriteria { get; set; } = new List<RefCriterion>();
}
