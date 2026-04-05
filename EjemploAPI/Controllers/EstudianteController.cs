using Microsoft.AspNetCore.Mvc;
using MiPrimeraAPI.BLL.Estudiante;
using EstudianteEntidad = MiPrimeraAPI.DAL.Entidades.Estudiante.Estudiante;

namespace PrimeraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstudianteController : ControllerBase
    {
        private readonly IEstudianteServicio estudianteServicio;

        public EstudianteController(IEstudianteServicio estudianteServicio)
        {
            this.estudianteServicio = estudianteServicio;
        }

        // GET: api/estudiante
        [HttpGet]
        public ActionResult<IEnumerable<EstudianteEntidad>> GetEstudiantes()
        {
            return Ok(estudianteServicio.GetEstudiantes());
        }

        // GET: api/estudiante/1
        [HttpGet("{id:int}")]
        public ActionResult<EstudianteEntidad> GetEstudiante(int id)
        {
            var estudiante = estudianteServicio.GetEstudiante(id);
            return Ok(estudiante);
        }

        // POST: api/estudiante
        [HttpPost]
        public ActionResult<EstudianteEntidad> PostEstudiante([FromBody] EstudianteEntidad estudiante)
        {
            estudianteServicio.AddEstudiante(estudiante);
            return CreatedAtAction(nameof(GetEstudiante), new { id = estudiante.Id }, estudiante);
        }

        // PUT: api/estudiante/1
        [HttpPut("{id:int}")]
        public ActionResult PutEstudiante(int id, [FromBody] EstudianteEntidad estudiante)
        {
            estudianteServicio.UpdateEstudiante(id, estudiante);
            return NoContent();
        }

        // DELETE: api/estudiante/1
        [HttpDelete("{id:int}")]
        public ActionResult DeleteEstudiante(int id)
        {
            estudianteServicio.DeleteEstudiante(id);
            return NoContent();
        }
    }
}