using EstudianteEntidad = MiPrimeraAPI.DAL.Entidades.Estudiante.Estudiante;

namespace MiPrimeraAPI.DAL.Estudiantes
{
    public interface IEstudianteRepositorio
    {
        IEnumerable<EstudianteEntidad> GetEstudiantes();
        EstudianteEntidad GetEstudiante(int id);
        void AddEstudiante(EstudianteEntidad estudiante);
        void UpdateEstudiante(int id, EstudianteEntidad estudiante);
        void DeleteEstudiante(int id);
    }
}