using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class Pegawai
{
    public int Id { get; set; }

    public string? IdUnit { get; set; }

    public string? IdBahagian { get; set; }

    public string? NoFail { get; set; }

    public string? Nama { get; set; }

    public string? NoKp { get; set; }

    public string? Emel { get; set; }

    public string? SkimPerkhidmatan { get; set; }

    public string? GredHakiki { get; set; }

    public string? NamaJawatan { get; set; }

    public string? GredDisandang { get; set; }

    public string? Kementerian { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Bahagian? IdBahagianNavigation { get; set; }

    public virtual Unit? IdUnitNavigation { get; set; }
}
