using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class Aktiviti
{
    public int IdAktiviti { get; set; }

    public int? IdSkt { get; set; }

    public string? Aktiviti1 { get; set; }

    public virtual SasaranKerja? IdSktNavigation { get; set; }

    public virtual ICollection<Lampiran> Lampirans { get; set; } = new List<Lampiran>();

    public virtual ICollection<PetunjukPrestasi> PetunjukPrestasis { get; set; } = new List<PetunjukPrestasi>();
}
