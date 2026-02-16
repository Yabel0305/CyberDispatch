using System;
using Azure.Messaging;
using CyberDispatch.API.Models; //pour avoir accès au class tables de la db
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace CyberDispatch.API.Services
{
    public class MatchingServices
    {
        private readonly AppDbData _context; // _context prcq _ est une convention de variable privé 
        // l'algo a besoin de la db , elle doit la stocker pour l'utiliser , "readonly" pour que une fois qu'il lui a donner la db elle puisse plus la changer , pour secu
        public MatchingServices(AppDbData context) //le constructeur doit recevoir le DbContext 
        {
            _context = context; // on met la connexion a la db dans un variable privé initialiser juste au dessus 
        }

        //Etape 1 recup la liste de dev
        public List<Developpeur> TopDev(string IdCve)
        {
            Incident Cve = _context.Incidents.Find(IdCve); //on vas chercher l'id de cve dans le context de la db et la stocker  dans une variable local
            
            if (Cve == null)
                return new List<Developpeur>(); //si le front envoie une cve qui n'existe pas on renvoie une liste vide pour par tout faire crash

            var Devs = _context.Developpeurs.Include(x => x.IdLangage) // on doit récup la list de devs, mais aussi leurs languages et leurs historiques,on utilise .Include pour les inclurent dans la list
                                            .Include(z => z.Historiques)
                                            .ToList();

            Dictionary<Developpeur, double> scores = new Dictionary<Developpeur, double>(); 
            // on utilise un dictionnaire pour stocker les scores , un dico c'est comme un page blanche avec une key relier a une value, ici une key Developpeur et relier a une value (int)score

            foreach(Developpeur _Dev in Devs) //l'attribution des scores
            {
                double score = 10;                                 // score de base à 10 points

                //Le dev connait le language
                bool connaitLang = _Dev.IdLangage.Any(y => y.IdLangage == Cve.IdLangage);   // .any renvoie true si au moins || Si le dev maitrise la langage du cve 

                if (connaitLang)
                    score *= 1.6;

                //le dev a taffer sur le fichier
                bool devApp = _Dev.Historiques.Any(w => w.IdFichier == Cve.IdFichier);  //si le dev a taffer sur le fichier de la cve

                if (devApp)
                    score *= 1.8;

                #region Aajouter
                //string experience = _Dev.Experience;             // < ----A ajouter a la db une exp pour chaque dev son Expérience
                //try
                //{
                //    if (experience == "Expert")
                //    {
                //        score *= 1.6;
                //    }
                //    else if (experience == "Intermediaire")
                //    {
                //        score *= 1.4;
                //    }
                //    else if (experience == "Debutant")
                //    {
                //        score *= 1.2;
                //    }
                //    else
                //    {
                //        throw new Exception("Expérience du Devloppeur Invalide");
                //    }
                //}
                //catch (Exception ex)
                //{
                //    Console.WriteLine(ex.Message);
                //}
                #endregion

                //le dev a la certif secu
                bool cerifSecu = _Dev.EstCertifieSecu == true;

                if (cerifSecu == true && Cve.ScoreCvss > 5)
                    score *= 1.4;

                int charge = _Dev.ChargeTravail ?? 0 ;   //on prend en compte la charge de travail du dev , ?? 0 de sécuriter quand _Dev.ChargeTravail est de type int? donc soit un int soit null --> ?? 0

                score *= Math.Pow(0.90,charge); // pour n charge , on enlève 10 % à son score => 10%^n
                

                scores.Add(_Dev, score);  // a la fin de chaque, on ajoute le score au dev en questions
            }


            return scores.OrderByDescending(v => v.Value).Select(u => u.Key).ToList(); //on classe par ordre décroissant les scores(value) ensuite on selectionne les dev(key) puis on les mets dans une liste (ca fonctionne prcq on retourne une list de dev ==> Bon type de retour) 
        }

        public void AffecterLeDev(string IdCve, int IdDev)
        {
            Incident Cve = _context.Incidents.FirstOrDefault(s => s.IdCve == IdCve); // on utiliser FirstOrDefault car contrairement a .Find() qui n'est spécialiste que de la clé primaire , lui cherche n'importe quel critère ( nom , date , id ) et il convertit ca en requete sql poûr la db 

            Developpeur Dev = _context.Developpeurs.Find(IdDev);// on recup le Dev choisis dans le contexte de la db 

            if (Cve == null || Dev == null) return; //si l'un d'entre eu n'existe pas on annule tout

            // on vas crée une nouvelle ligne dans la table affectation de la db 
            var Affectation = new Affectation
            {
                IdDev = IdDev, 
                IdCve = IdCve,
                DateAffectation = DateOnly.FromDateTime(DateTime.Now), // on recup la date , dans la db , date_affection est de type date(only) mais j'ajouter l'heure par DateTime.Now

                ScorePertinence = 10,
            };

            _context.Affectations.Add(Affectation);

            Dev.ChargeTravail = (Dev.ChargeTravail ?? 0) + 1; //on ajoute un project a la charge de travail du dev choisis

            _context.SaveChanges(); // pour sauvegarder l'affectation dans la db
        }
    }
}
