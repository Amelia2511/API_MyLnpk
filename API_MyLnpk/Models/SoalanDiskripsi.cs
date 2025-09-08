using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class SoalanDiskripsi
{
    public int IdSoalanDis { get; set; }

    public int? IdSoalan { get; set; }

    public string? Diskripsi { get; set; }

    public bool? Status { get; set; }

    public virtual Soalan? IdSoalanNavigation { get; set; }
}
