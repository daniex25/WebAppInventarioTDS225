using System.ComponentModel.DataAnnotations;

namespace WebAppInventarioTDS225.Models.Entidades
{
    public class UnidadMedida
    {
        [Key]
        [Display(Name = "Id")]
        [Required]
        public string IdUnidadMedida { get; set; }
        [Display(Name = "Nombre")]
        [Required]
        public string Nombre { get; set; }

        public virtual ICollection<Producto> Producto { get; set; }
    }
}
