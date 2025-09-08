using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class Akaun
{
    public int Id { get; set; }

    public string? NoKp { get; set; }

    public byte[]? PasswordHash { get; set; }

    public byte[]? PasswordSalt { get; set; }
}
