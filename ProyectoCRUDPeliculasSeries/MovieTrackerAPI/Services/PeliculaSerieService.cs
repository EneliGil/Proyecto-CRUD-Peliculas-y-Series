using MovieTrackerAPI.Interfaces;
using MovieTrackerAPI.Models;

namespace MovieTrackerAPI.Services
{
    public class PeliculaSerieService : IPeliculaSerieService
    {
        private List<PeliculaSerie> lista = new List<PeliculaSerie>();

        public List<PeliculaSerie> GetAll()
        {
            return lista;
        }

        public PeliculaSerie GetById(int id)
        {
            return lista.FirstOrDefault(p => p.Id == id);
        }

        public PeliculaSerie Create(PeliculaSerie peliculaSerie)
        {
            peliculaSerie.Id = lista.Count + 1;
            lista.Add(peliculaSerie);
            return peliculaSerie;
        }

        public PeliculaSerie Update(PeliculaSerie peliculaSerie)
        {
            var existente = lista.FirstOrDefault(p => p.Id == peliculaSerie.Id);

            if (existente == null)
                return null;

            existente.Titulo = peliculaSerie.Titulo;
            existente.Genero = peliculaSerie.Genero;
            existente.Tipo = peliculaSerie.Tipo;
            existente.Estado = peliculaSerie.Estado;
            existente.Plataforma = peliculaSerie.Plataforma;

            return existente;
        }

        public bool Delete(int id)
        {
            var pelicula = lista.FirstOrDefault(p => p.Id == id);

            if (pelicula == null)
                return false;

            lista.Remove(pelicula);
            return true;
        }
    }
}