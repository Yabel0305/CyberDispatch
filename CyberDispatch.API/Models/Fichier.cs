using System;
using System.Collections.Generic;

namespace CyberDispatch.API.Models;

public partial class Fichier
{
    public int IdFichier { get; set; }

    public string CheminFichier { get; set; } = null!;

    public virtual ICollection<Historique> Historiques { get; set; } = new List<Historique>();

    public virtual ICollection<Incident> Incidents { get; set; } = new List<Incident>();
}
