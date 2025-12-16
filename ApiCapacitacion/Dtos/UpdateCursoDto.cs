using System.ComponentModel.DataAnnotations;

namespace ApiCapacitacion.Dtos
{
    public class UpdateCursoDto
    {
        [Required]
        public int IdCurso { get; set; }

        [Required(ErrorMessage = "El curso debe tener un nombre.")]
        [MaxLength(100, ErrorMessage = "El maximo son 100 caracteres.")]
        public string Nombre { get; set; }
        [Required]
        public int CupoMaximo { get; set; }
        [Required]
        public int Inscritos { get; set; }
    }
}
