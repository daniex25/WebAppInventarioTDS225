using WebAppInventarioTDS225.Data.Interface;
using WebAppInventarioTDS225.Models.Entidades;

namespace WebAppInventarioTDS225.Data.AccesoDatos
{
    public class CategoriaDA: CategoriaIDA
    {
        public IEnumerable<Categoria> GetCategoria()
        {
            var ListadoCategoria = new List<Categoria>();
            using (var db = new ApplicationDbContext())
            {
                ListadoCategoria = db.Categoria.ToList();
            }
            return ListadoCategoria;
        }
    }
}
