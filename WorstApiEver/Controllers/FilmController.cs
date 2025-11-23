using BStorm.Tools.Database;
using Microsoft.AspNetCore.Mvc;
using System.Data.Common;
using WorstApiEver.Domain.Entities;


namespace WorstApiEver.Controllers
{
    [Route("api/[controller]")] // met à cette classe l'étiquette controleur d'api: définit des comportements automatiques(validation modèles, erreurs..)
    [ApiController] // route : définit le modèle de routage. api : indique que toutes les routes commenceront par api/controller(controller sous-entendu film donc api/film
    public class FilmController : ControllerBase
    {
        private readonly DbConnection _dbConnection;
        public FilmController(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                _dbConnection.Open();
                IEnumerable<Films> films = _dbConnection.ExecuteReader(
                    "SELECT id, nom, name FROM films;",
                    datareader => new Films(
                        (int)datareader["id"], 
                        (string)datareader["nom"], 
                        (string)datareader["name"])
                    ).ToList();
                return Ok(films);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        
    }
}
