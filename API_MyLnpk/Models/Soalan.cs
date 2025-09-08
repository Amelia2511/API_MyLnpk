using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class Soalan
{
    public int IdSoalan { get; set; }

    public int? IdKriteria { get; set; }

    public string? Tajuk { get; set; }

    public bool? Status { get; set; }

    public virtual Kriterium? IdKriteriaNavigation { get; set; }

    public virtual ICollection<MarkahSoalan> MarkahSoalans { get; set; } = new List<MarkahSoalan>();

    public virtual ICollection<SoalanDiskripsi> SoalanDiskripsis { get; set; } = new List<SoalanDiskripsi>();
}
