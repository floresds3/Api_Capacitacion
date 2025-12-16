using System.ComponentModel.DataAnnotations;

namespace ApiCapacitacion.Dtos
{
    public class CreateCursoDtb
    {
        [Required(ErrorMessage = "El curso debe tener un nombre.")]
        [MaxLength(100, ErrorMessage = "El maximo son 100 carácteres")]
        public string Nombre { get; set; }
        [Required]
        public int CupoMaximo { get; set; }
        [Required]
        public int Inscritos { get; set; }
    }
}
