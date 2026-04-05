using MovieTrackerAPI.Models;

namespace MovieTrackerAPI.Interfaces
{
    public interface IPeliculaSerieService
    {
        List<PeliculaSerie> GetAll();
        PeliculaSerie GetById(int id);
        PeliculaSerie Create(PeliculaSerie peliculaSerie);
        PeliculaSerie Update(PeliculaSerie peliculaSerie);
        bool Delete(int id);
    }
}