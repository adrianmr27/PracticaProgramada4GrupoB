using System.ComponentModel.DataAnnotations;

namespace EjemploAPIMVC.Models
{
    public class EstudianteDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Apellido { get; set; } = string.Empty;

        public int Edad { get; set; }

        public string Carrera { get; set; } = string.Empty;

        public double Promedio { get; set; }
    }
}
