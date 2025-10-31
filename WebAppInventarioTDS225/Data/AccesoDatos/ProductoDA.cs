using Microsoft.EntityFrameworkCore;
using NuGet.Protocol;
using WebAppInventarioTDS225.Data;
using WebAppInventarioTDS225.Data.Interface;
using WebAppInventarioTDS225.Models.Entidades;

namespace WebAppInventarioTDS225.Data.AccesoDatos
{
    public class ProductoDA: ProductoIDA
    {
        public IEnumerable<Producto> GetProducto()
        {
            var Listado = new List<Producto>();
            using (var db = new ApplicationDbContext())
            {
                Listado = db.Producto.Include(item => item.Categoria).Include(item => item.UnidadMedida).ToList();
            }
            return Listado;
        }

        public int InsertProducto(Producto entidad)
        {
            int resultado = 0;
            using (var db = new ApplicationDbContext())
            {
                db.Add(entidad); //seleccionamoss el registro
                db.SaveChanges(); //guardamos en la db
                resultado = entidad.IdProducto; //retornamos el id del registro insertado
            }
            return resultado;

        }

        public Producto GetIdProducto(int id)
        {
            var resultado = new Producto();
            using (var db = new ApplicationDbContext())
            {
                resultado = db.Producto.Where(item => item.IdProducto == id).FirstOrDefault();
            }
            return resultado;
        }

        public Boolean UpdateProducto(Producto entity)
        {
            var resultado = false;
            using (var db = new ApplicationDbContext())
            {
                db.Producto.Attach(entity); //Referenciamos la fila
                db.Entry(entity).State = EntityState.Modified; //Marcamos como modificado
                db.Entry(entity).Property(item => item.Registro).IsModified = false; //No modificamos la fecha de registro
                resultado = db.SaveChanges() != 0; //Guardamos los cambios
            }
            return resultado;
        }
    

    public Boolean DeleteProducto(int id)   
        {
            var resultado = false;
            using (var db = new ApplicationDbContext())
            {
                var entity = new Producto() { IdProducto = id };
                db.Producto.Attach(entity); //Referenciamos la fila
                db.Producto.Remove(entity); //Marcamos como eliminado
                resultado = db.SaveChanges() != 0; //Guardamos los cambios
            }
            return resultado;
        }
    }
}