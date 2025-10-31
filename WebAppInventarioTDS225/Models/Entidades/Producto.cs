using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppInventarioTDS225.Models.Entidades
{
    public class Producto
    {
        [Key]
        [Display(Name ="Id")]
        [Required]
        public int IdProducto { get; set; }

        [Display(Name ="Nombre")]
        [Required(ErrorMessage ="Debe de ingresar el nombre del producto")]
        [MaxLength(80, ErrorMessage ="El nombre no debe de tener más de 80 caracteres")]
        public string Nombre { get; set; }

        [Display(Name ="Código")]
        [Required(ErrorMessage ="Debe de ingresar el código del producto")]
        [MaxLength(15, ErrorMessage ="El código no debe de tener más de 15 caracteres")]
        public string Codigo { get; set; }

        [Display(Name ="Stock")]
        [Required(ErrorMessage ="Debe de ingresar el precio del producto")]
        public int Stock { get; set; }

        [Display(Name ="Precio")]
        [Required(ErrorMessage ="Debe de ingresar el precio del producto")]
        public int Precio { get; set; }

        [Display(Name ="Registro")]
        [Required]
        public DateTime Registro { get; set; }

        public int IdCategoria { get; set; }
        [ForeignKey("IdCategoria")]
        public virtual Categoria Categoria { get; set; }

        //[Display(Name ="UM")]
        //[Required(ErrorMessage ="Debe de ingresar la unidad de medida del producto")]
        //[MaxLength(10, ErrorMessage ="La unidad de medida no debe de tener más de 10 caracteres")]
        public string IdUnidadMedida { get; set; }

        [ForeignKey("IdUnidadMedida")]
        public virtual UnidadMedida UnidadMedida { get; set; }

        [Display(Name ="Modificación")]
        public DateTime? Modificacion { get; set; }
    }
}
