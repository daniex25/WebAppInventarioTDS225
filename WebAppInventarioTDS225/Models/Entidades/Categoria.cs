using System.ComponentModel.DataAnnotations;

namespace WebAppInventarioTDS225.Models.Entidades
{
    public class Categoria
    {
        [Key]
        [Display(Name = "Id")]
        [Required]
        public int IdCategoria { get; set; }
        [Display(Name = "Nombre")]
        [Required]
        [MaxLength(35)]
        public string Nombre { get; set; }
        public virtual ICollection<Producto> Producto { get; set; }
    }
}
