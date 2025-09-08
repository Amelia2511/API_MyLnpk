using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class PegawaiDinilai
{
    public int Id { get; set; }

    public string? IdUnit { get; set; }

    public string? Nama { get; set; }

    public string? NoKp { get; set; }

    public string? Emel { get; set; }

    public string? SkimPerkhidmatan { get; set; }

    public string? GredHakiki { get; set; }

    public string? NamaJawatan { get; set; }

    public string? GredDisandang { get; set; }

    public DateOnly? TarikhMulaKontrak { get; set; }

    public DateOnly? TarikhAkhirKontrak { get; set; }

    public string? TempatBertugas { get; set; }

    public int? IdPpp { get; set; }

    public int? IdPpk { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Unit? IdUnitNavigation { get; set; }

    public virtual ICollection<Kontrak> Kontraks { get; set; } = new List<Kontrak>();

    public virtual ICollection<SasaranKerja> SasaranKerjas { get; set; } = new List<SasaranKerja>();
}
