using System.ComponentModel.DataAnnotations;

namespace WebAppInventarioTDS225.Models.Entidades
{
    public class Responsable
    {
        [Key]
        [Display(Name ="Id")]
        [Required]
        public int IdResponsable { get; set; }

        [Display(Name = "Nombres")]
        [Required]
        [MaxLength(100)]
        public string Nombres { get; set; }

        [Display(Name = "Apellidos")]
        [Required]
        [MaxLength(100)]
        public string Apellidos { get; set; }

        [Display(Name = "Dni")]
        [Required]
        [MaxLength(8)]
        public string DNI { get; set; }

        [Display(Name = "Direccion")]
        [Required]
        [MaxLength(150)]
        public string Direccion { get; set; }

        [Display(Name = "Cargo")]
        [Required]
        [MaxLength(25)]
        public string Cargo { get; set; }
    }
}
