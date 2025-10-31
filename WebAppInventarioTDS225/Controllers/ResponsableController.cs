using Microsoft.AspNetCore.Mvc;
using WebAppInventarioTDS225.Models.Entidades;

namespace WebAppInventarioTDS225.Controllers
{
    public class ResponsableController : Controller
    {
        public List<Responsable> GetResponsable()
        {
            var objResponsable = new List<Responsable>();
            objResponsable.Add(new Responsable()
            {
                IdResponsable = 1,
                Nombres = "Julio Cesar",
                Apellidos = "Ipanaque Andres",
                DNI = "40863921",
                Direccion = "Av. Las Camelias 123",
                Cargo = "Gerente de Operaciones"
            });

            objResponsable.Add(new Responsable()
            {
                IdResponsable = 2,
                Nombres = "Carlos Alberto",
                Apellidos = "Torres Lara",
                DNI = "40234214",
                Direccion = "Av. Las Casuarinas 123",
                Cargo = "Gerente de Inventarios"
            });

            objResponsable.Add(new Responsable()
            {
                IdResponsable = 3,
                Nombres = "Maria Luisa",
                Apellidos = "Ramirez Luna",
                DNI = "48769234",
                Direccion = "Av. Los Olivos 122",
                Cargo = "Gerente de Almacen"
            });

            objResponsable.Add(new Responsable()
            {
                IdResponsable = 4,
                Nombres = "Angel Luis",
                Apellidos = "Barretos Torees",
                DNI = "40976539",
                Direccion = "Av. Santa Isolina 145",
                Cargo = "Gerente de Contabilidad"
            });

            objResponsable.Add(new Responsable()
            {
                IdResponsable = 5,
                Nombres = "Carlos Luis",
                Apellidos = "Arenas Torres",
                DNI = "40896583",
                Direccion = "Av. Las Casuarinas 178",
                Cargo = "Gerente de Logística"
            });
            return objResponsable;
        }
        public IActionResult VBIndex()
        {
            ViewBag.Title = "Listado de Responsables";
            var modelVB = GetResponsable();
            ViewBag.InformacionResp = modelVB;
            return View();
        }

        public IActionResult VDIndex()
        {
            ViewData["Titulo"] = "Listado de Responsables";
            var modelVD = GetResponsable();
            ViewData["Listado"] = modelVD;
            return View();
        }
    }
}
