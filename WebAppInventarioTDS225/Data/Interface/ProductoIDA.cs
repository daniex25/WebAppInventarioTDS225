using WebAppInventarioTDS225.Models.Entidades;

namespace WebAppInventarioTDS225.Data.Interface
{
    public interface ProductoIDA
    {
        IEnumerable<Producto> GetProducto();

        public int InsertProducto(Producto entidad);

        public Producto GetIdProducto(int id);

        public Boolean UpdateProducto(Producto entity);

        public Boolean DeleteProducto(int id);
    }
}
