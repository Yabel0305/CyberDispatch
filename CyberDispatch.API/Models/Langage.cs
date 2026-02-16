using System;
using System.Collections.Generic;

namespace CyberDispatch.API.Models;

public partial class Langage
{
    public int IdLangage { get; set; }

    public string NomLangage { get; set; } = null!;

    public virtual ICollection<Incident> Incidents { get; set; } = new List<Incident>();

    public virtual ICollection<Developpeur> IdDevs { get; set; } = new List<Developpeur>();
}
