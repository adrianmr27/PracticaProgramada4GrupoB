using EstudianteEntidad = MiPrimeraAPI.DAL.Entidades.Estudiante.Estudiante;

namespace MiPrimeraAPI.BLL.Estudiante
{
    public interface IEstudianteServicio
    {
        IEnumerable<EstudianteEntidad> GetEstudiantes();
        EstudianteEntidad GetEstudiante(int id);
        void AddEstudiante(EstudianteEntidad estudiante);
        void UpdateEstudiante(int id, EstudianteEntidad estudiante);
        void DeleteEstudiante(int id);
    }
}