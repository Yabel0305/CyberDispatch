using System;
using System.Collections.Generic;

namespace CyberDispatch.API.Models;

public partial class VueTableauBord
{
    public string CodeCve { get; set; } = null!;

    public decimal? Gravité { get; set; }

    public string Langage { get; set; } = null!;

    public string FichierVulnérable { get; set; } = null!;

    public string DéveloppeurAssigné { get; set; } = null!;

    public int? ChargeTickets { get; set; }

    public string ExpertSécu { get; set; } = null!;

    public int? ScoreDeMatching { get; set; }

    public DateOnly? DateDAssignation { get; set; }
}
