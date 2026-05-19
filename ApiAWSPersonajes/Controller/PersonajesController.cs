using ApiAWSPersonajes.Models;
using ApiAWSPersonajes.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ApiAWSPersonajes.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonajesController : ControllerBase
    {
        private RepositoryTelevision repo;
        public PersonajesController(RepositoryTelevision repo)
        {
            this.repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<List<Personaje>>> GetPersonajes()
        {
            return await this.repo.GetPersonajesAsync();
        }
        [HttpPost]
        public async Task<ActionResult> Create(int idPersonaje, string nombre, string imagen)
        {
            await this.repo.CreatePersonajeAsync(idPersonaje, nombre, imagen);
            return Ok();
        }
    }
}
