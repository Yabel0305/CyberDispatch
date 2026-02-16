using System;
using System.Collections.Generic;

namespace CyberDispatch.API.Models;

public partial class Affectation
{
    public string IdCve { get; set; } = null!;

    public int IdDev { get; set; }

    public int? ScorePertinence { get; set; }

    public DateOnly? DateAffectation { get; set; }

    public virtual Incident IdCveNavigation { get; set; } = null!;

    public virtual Developpeur IdDevNavigation { get; set; } = null!;
}


