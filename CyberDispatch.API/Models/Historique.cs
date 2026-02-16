using System;
using System.Collections.Generic;

namespace CyberDispatch.API.Models;

public partial class Historique
{
    public int IdDev { get; set; }

    public int IdFichier { get; set; }

    public DateTime? DateModif { get; set; }

    public virtual Developpeur IdDevNavigation { get; set; } = null!;

    public virtual Fichier IdFichierNavigation { get; set; } = null!;
}
