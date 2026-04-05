using MiPrimeraAPI.DAL.Estudiantes;
using EstudianteEntidad = MiPrimeraAPI.DAL.Entidades.Estudiante.Estudiante;

namespace MiPrimeraAPI.BLL.Estudiante
{
    public class EstudianteServicio : IEstudianteServicio
    {
        private readonly IEstudianteRepositorio repo;

        public EstudianteServicio(IEstudianteRepositorio repo)
        {
            this.repo = repo;
        }

        public IEnumerable<EstudianteEntidad> GetEstudiantes()
        {
            return repo.GetEstudiantes();
        }

        public EstudianteEntidad GetEstudiante(int id)
        {
            return repo.GetEstudiante(id);
        }

        public void AddEstudiante(EstudianteEntidad estudiante)
        {
            repo.AddEstudiante(estudiante);
        }

        public void UpdateEstudiante(int id, EstudianteEntidad estudiante)
        {
            repo.UpdateEstudiante(id, estudiante);
        }

        public void DeleteEstudiante(int id)
        {
            repo.DeleteEstudiante(id);
        }
    }
}