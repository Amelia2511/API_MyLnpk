using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class CriteriaDescription
{
    public int Id { get; set; }

    public string? Description { get; set; }

    public bool? Status { get; set; }

    public virtual ICollection<MarkahPenilaian> MarkahPenilaians { get; set; } = new List<MarkahPenilaian>();

    public virtual ICollection<RefCriterion> RefCriteria { get; set; } = new List<RefCriterion>();
}
