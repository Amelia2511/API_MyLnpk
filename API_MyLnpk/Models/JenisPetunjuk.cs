using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class JenisPetunjuk
{
    public int IdJenis { get; set; }

    public string? Jenis { get; set; }

    public bool? Status { get; set; }

    public virtual ICollection<PetunjukPrestasi> PetunjukPrestasis { get; set; } = new List<PetunjukPrestasi>();
}
