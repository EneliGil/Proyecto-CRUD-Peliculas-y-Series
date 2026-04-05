using Microsoft.AspNetCore.Mvc;
using MovieTrackerAPI.Interfaces;
using MovieTrackerAPI.Models;

namespace MovieTrackerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PeliculaSerieController : ControllerBase
    {
        private readonly IPeliculaSerieService _service;

        public PeliculaSerieController(IPeliculaSerieService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var pelicula = _service.GetById(id);

            if (pelicula == null)
                return NotFound();

            return Ok(pelicula);
        }

        [HttpPost]
        public IActionResult Post(PeliculaSerie peliculaSerie)
        {
            return Ok(_service.Create(peliculaSerie));
        }

        [HttpPut]
        public IActionResult Put(PeliculaSerie peliculaSerie)
        {
            var actualizada = _service.Update(peliculaSerie);

            if (actualizada == null)
                return NotFound();

            return Ok(actualizada);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_service.Delete(id))
                return NotFound();

            return Ok();
        }
    }
}