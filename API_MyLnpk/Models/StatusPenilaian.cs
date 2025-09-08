using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class StatusPenilaian
{
    public int Id { get; set; }

    public string? NamaStatus { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<SasaranKerja> SasaranKerjas { get; set; } = new List<SasaranKerja>();
}
