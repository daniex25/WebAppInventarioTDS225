using WebAppInventarioTDS225.Data.Interface;
using WebAppInventarioTDS225.Models.Entidades;

namespace WebAppInventarioTDS225.Data.AccesoDatos
{
    public class UnidadMedidaDA: UnidadMedidaIDA
    {
        public IEnumerable<UnidadMedida> GetUnidadMedida()
        {
            var ListadoUnidadMedida = new List<UnidadMedida>();
            using (var db = new ApplicationDbContext())
            {
                ListadoUnidadMedida = db.UnidadMedida.ToList();
            }
            return ListadoUnidadMedida;
        }
    }
}
