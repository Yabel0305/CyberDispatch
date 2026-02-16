using System;
using System.Collections.Generic;

namespace CyberDispatch.API.Models;

public partial class Incident
{
    public string IdCve { get; set; } = null!;

    public decimal? ScoreCvss { get; set; }

    public int IdLangage { get; set; }

    public int IdFichier { get; set; }

    public virtual ICollection<Affectation> Affectations { get; set; } = new List<Affectation>();

    public virtual Fichier IdFichierNavigation { get; set; } = null!;

    public virtual Langage IdLangageNavigation { get; set; } = null!;
}
