using System.ComponentModel.DataAnnotations;

namespace MiPrimeraAPI.DAL.Entidades.Estudiante
{
    public class Estudiante
    {
        [Range(1, int.MaxValue, ErrorMessage = "Id debe ser mayor que 0")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nombre requerido")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Apellido requerido")]
        public string Apellido { get; set; } = string.Empty;

        [Range(1, 120, ErrorMessage = "Edad fuera de rango")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "Carrera requerida")]
        public string Carrera { get; set; } = string.Empty;

        [Range(0, 100, ErrorMessage = "Promedio debe estar entre 0 y 100")]
        public double Promedio { get; set; }
    }
}