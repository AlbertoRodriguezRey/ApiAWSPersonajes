using ApiAWSPersonajes.Data;
using ApiAWSPersonajes.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAWSPersonajes.Repositories
{
    public class RepositoryTelevision
    {
        private TelevisionContext context;
        public RepositoryTelevision(TelevisionContext context)
        {
            this.context = context;
        }

        public async Task<List<Personaje>> GetPersonajesAsync()
        {
            return await context.Personajes.ToListAsync();
        }

        public async Task<int> GetMaxIdPersonakeAsync()
        {
            return await context.Personajes.MaxAsync(x => x.IdPersonaje);
        }

        public async Task CreatePersonajeAsync(int idPersonaje, string nombre, string imagen)
        {
            Personaje p = new Personaje();
            p.IdPersonaje = await this.GetMaxIdPersonakeAsync();
            p.Nombre = nombre;
            p.Imagen = imagen;
            await this.context.Personajes.AddAsync(p);
            await this.context.SaveChangesAsync();
        }
    }
}
