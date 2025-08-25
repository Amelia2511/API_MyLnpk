using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class StatusPenilaian
{
    public int Id { get; set; }

    public string? Status { get; set; }

    public bool? IsActive { get; set; }
}
