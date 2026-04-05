using EstudianteEntidad = MiPrimeraAPI.DAL.Entidades.Estudiante.Estudiante;

namespace MiPrimeraAPI.DAL.Estudiantes
{
    public class EstudianteRepositorio : IEstudianteRepositorio
    {
        private static readonly List<EstudianteEntidad> estudiantes =
        [
            new EstudianteEntidad { Id = 1, Nombre = "Ana", Apellido = "Lopez", Edad = 20, Carrera = "Ingeniería", Promedio = 85 },
            new EstudianteEntidad { Id = 2, Nombre = "Luis", Apellido = "Perez", Edad = 22, Carrera = "Medicina", Promedio = 90 },
            new EstudianteEntidad { Id = 3, Nombre = "Maria", Apellido = "Gomez", Edad = 19, Carrera = "Derecho", Promedio = 88 }
        ];

        public IEnumerable<EstudianteEntidad> GetEstudiantes()
        {
            return estudiantes;
        }

        public EstudianteEntidad GetEstudiante(int id)
        {
            var estudiante = estudiantes.FirstOrDefault(x => x.Id == id);
            if (estudiante is null)
            {
                throw new KeyNotFoundException("Estudiante no encontrado");
            }

            return estudiante;
        }

        public void AddEstudiante(EstudianteEntidad estudiante)
        {
            if (estudiante is null)
                throw new ArgumentNullException(nameof(estudiante));

            if (estudiantes.Any(x => x.Id == estudiante.Id))
                throw new InvalidOperationException("Ya existe un estudiante con ese Id");

            estudiantes.Add(estudiante);
        }

        public void UpdateEstudiante(int id, EstudianteEntidad estudiante)
        {
            if (estudiante is null)
                throw new ArgumentNullException(nameof(estudiante));

            var indice = estudiantes.FindIndex(x => x.Id == id);
            if (indice < 0)
                throw new KeyNotFoundException("Estudiante no encontrado");

            if (id != estudiante.Id && estudiantes.Any(x => x.Id == estudiante.Id))
                throw new InvalidOperationException("Ya existe un estudiante con el nuevo Id");

            estudiantes[indice] = estudiante;
        }

        public void DeleteEstudiante(int id)
        {
            var estudiante = estudiantes.FirstOrDefault(x => x.Id == id);
            if (estudiante is null)
                throw new KeyNotFoundException("Estudiante no encontrado");

            estudiantes.Remove(estudiante);
        }
    }
}