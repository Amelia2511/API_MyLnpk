using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class RefCriterion
{
    public int Id { get; set; }

    public int? CriId { get; set; }

    public int? TitleId { get; set; }

    public int? DescId { get; set; }

    public virtual Criterion? Cri { get; set; }

    public virtual CriteriaDescription? Desc { get; set; }

    public virtual CriteriaTitle? Title { get; set; }
}
