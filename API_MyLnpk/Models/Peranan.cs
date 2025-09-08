using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class Peranan
{
    public int IdPeranan { get; set; }

    public string? Kod { get; set; }

    public string? Nama { get; set; }

    public bool? Status { get; set; }
}
