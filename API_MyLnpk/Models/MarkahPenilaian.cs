using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class MarkahPenilaian
{
    public int Id { get; set; }

    public int? SktId { get; set; }

    public int? EmpId { get; set; }

    public int? CriId { get; set; }

    public int? TitleId { get; set; }

    public int? DescId { get; set; }

    public int? RoleType { get; set; }

    public int? Mark { get; set; }

    public int? EvaluatorId { get; set; }

    public int? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Criterion? Cri { get; set; }

    public virtual CriteriaDescription? Desc { get; set; }

    public virtual JenisPeranan? RoleTypeNavigation { get; set; }

    public virtual CriteriaTitle? Title { get; set; }
}
