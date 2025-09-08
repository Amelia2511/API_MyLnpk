using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class MarkahSoalan
{
    public int IdMarkahSoalan { get; set; }

    public int? IdPenilaian { get; set; }

    public int? IdSoalan { get; set; }

    public int? Markah { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public virtual Penilaian? IdPenilaianNavigation { get; set; }

    public virtual Soalan? IdSoalanNavigation { get; set; }
}
