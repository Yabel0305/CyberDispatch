using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CyberDispatch.API.Services;
using System.Reflection.Metadata.Ecma335;
using CyberDispatch.API.Models; // pour avoir acces a l'ago de matching

namespace CyberDispatch.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchingController : ControllerBase
    {
        private readonly MatchingServices _matching ;
        public MatchingController(MatchingServices matching) //le constructeur doit recevoir l'algo  
        {
            _matching = matching; // on met la connexion a l'algo dans un variable privé initialiser juste au dessus
        }

        [HttpGet("Trouver/{IdCve}")] // voici l'addresse URL que le controller est pret recevoir
        
        public ActionResult<List<Developpeur>> TrouverDev(string IdCve) // utilisation de ActionResult, c'est une Enveloppe qui contient de détails pour le navigateur, l'enveloppe contient une liste de dev 
        {


            try
            {
                var DevPertinent = _matching.TopDev(IdCve); // on appelle la méthode pour trouver le meilleur dev

                if (DevPertinent == null || DevPertinent.Count == 0)
                {
                    return NotFound("Aucun développeur trouvé pour cette CVE"); // si aucun dev n'a était choisi , on renvoie une erreur HTTP 404 ( not found) 
                }

                return Ok(DevPertinent); // utilisation de OK() pour renvoyer un code HTTP 200 pour dire que tout c'est bien passer 
            }
            catch (Exception erreur)
            {
                return BadRequest("Erreur lors de la recherche : " + erreur.Message); // si il y'a une exception quelconque, on envoie une erreur http 400 ( bad request)  
            }
        }

        [HttpPost("Affecter")]
        public ActionResult AffecterDev(string IdCve, int IdDev)
        {
            try
            {
                _matching.AffecterLeDev(IdCve, IdDev); // on appelle la méthode pour affecter le dev

                
                return Ok("Le développeur a été affecté avec succès ") ;// utilisation de OK() pour renvoyer un code HTTP 200 pour dire que tout c'est bien passer 
            }
            catch (Exception ex)
            {
                return BadRequest("Impossible d'affecter le développeur : " + ex.Message); // si il y'a une exception quelconque, on envoie une erreur http 400 ( bad request)  
            }

        }
    }
}
