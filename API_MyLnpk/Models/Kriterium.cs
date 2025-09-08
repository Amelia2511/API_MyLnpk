using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class Kriterium
{
    public int IdKriteria { get; set; }

    public string? Tajuk { get; set; }

    public string? Instant { get; set; }

    public bool? Status { get; set; }

    public virtual ICollection<Soalan> Soalans { get; set; } = new List<Soalan>();
}
