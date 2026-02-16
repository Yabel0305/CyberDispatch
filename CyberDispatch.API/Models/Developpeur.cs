using System;
using System.Collections.Generic;

namespace CyberDispatch.API.Models;

public partial class Developpeur // public "partial" c'est une sécurité pour qui si un collègue ajoute une colonne a la db ou regénere la db, ca n'écrase pas mon fichier Devveloper.cs ; y'a une copie synchroniser qui appartient a moi et une a la db 
{
    public int IdDev { get; set; } //Pour recup l'id du Dev dans la Db

    public string NomDev { get; set; } = null!;// pour recup sont noms mais on ajoute   = null!  en sécurité pour dire qu'il ne doit pas s'inqueter meme si on dirait que y'a null , la Db promet qu'il y'aura !null 

    public int? ChargeTravail { get; set; } //Pour récup la charge de travail,  int? prcq la charge de travail peut etre null -> 0 Project en cours

    public bool? EstCertifieSecu { get; set; } //Pour recup si certifSecu , bool? -> peut etre null 

    public virtual ICollection<Affectation> Affectations { get; set; } = new List<Affectation>(); //ICollection c'est une liste 
    
    // virtual est un mot clefs qui permet a de dire a EntityFramework de aller chercher les affectations seulement si on les demandes pour pas tout charger inutilement

    public virtual ICollection<Historique> Historiques { get; set; } = new List<Historique>();

    public virtual ICollection<Langage> IdLangage { get; set; } = new List<Langage>();
}
 