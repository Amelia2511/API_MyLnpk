using System;
using System.Collections.Generic;

namespace API_MyLnpk.Models;

public partial class Puratum
{
    public int IdPurata { get; set; }

    public int? IdSkt { get; set; }

    public int? IdHistoryLatest { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual PurataHistory? IdHistoryLatestNavigation { get; set; }

    public virtual SasaranKerja? IdSktNavigation { get; set; }
}
