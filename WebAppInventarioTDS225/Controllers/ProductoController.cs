using Microsoft.AspNetCore.Mvc;
using WebAppInventarioTDS225.Models.Entidades;


using WebAppInventarioTDS225.Data.AccesoDatos;
using WebAppInventarioTDS225.Data.Interface;
using X.PagedList.Extensions;
using Microsoft.AspNetCore.Authorization;
namespace WebAppInventarioTDS225.Controllers
{
    [Authorize]
    public class ProductoController : Controller
    {
        private readonly ProductoIDA productoDA;
        private readonly CategoriaIDA categoriaDA;
        private readonly UnidadMedidaIDA unidadMedidaDA;
        public ProductoController(ProductoIDA productoDA, CategoriaIDA categoriaDA, UnidadMedidaIDA unidadMedidaDA)
        {
            this.productoDA = productoDA;
            this.categoriaDA = categoriaDA;
            this.unidadMedidaDA = unidadMedidaDA;
        }
        public List<Producto> GetProducto()
        {
            var ObjInformacion = new List<Producto>();
            ObjInformacion.Add(new Producto
            {
                IdProducto = 1,
                Nombre = "Rodaje skf 125",
                Codigo = "R001",
                //  UnidadMedidad = "UND",
                Stock = 20,
                Precio = 45,
                Registro = DateTime.Now,

            });

            ObjInformacion.Add(new Producto
            {
                IdProducto = 2,
                Nombre = "Aceite Shell Rimula 25w50",
                Codigo = "A001",
                //  UnidadMedidad = "GALON",
                Stock = 10,
                Precio = 25,
                Registro = DateTime.Now,
            });

            ObjInformacion.Add(new Producto
            {
                IdProducto = 3,
                Nombre = "Rodaje skf 485",
                Codigo = "R002",
                //  UnidadMedidad = "UND",
                Stock = 20,
                Precio = 35,
                Registro = DateTime.Now,
            });

            ObjInformacion.Add(new Producto
            {
                IdProducto = 4,
                Nombre = "Aceite Tection 25w50",
                Codigo = "A002",
                // UnidadMedidad = "GALON",
                Stock = 20,
                Precio = 25,
                Registro = DateTime.Now,
            });

            ObjInformacion.Add(new Producto
            {
                IdProducto = 5,
                Nombre = "Filtros de AceiteFL123",
                Codigo = "F001",
                // UnidadMedidad = "UND",
                Stock = 12,
                Precio = 25,
                Registro = DateTime.Now,
            });

            ObjInformacion.Add(new Producto
            {
                IdProducto = 6,
                Nombre = "Filtros de Aceite AF452",
                Codigo = "F002",
                // UnidadMedidad = "UND",
                Stock = 12,
                Precio = 11,
                Registro = DateTime.Now,
            });
            return ObjInformacion;
        }
        public IActionResult MIndex()
        {
            var modeloInf = GetProducto();
            return View(modeloInf);
        }

        public IActionResult ListadoProducto(int page=1)
        {
            var pageNumber = page;
            var modelo = productoDA.GetProducto();
            var informacionDB = modelo.OrderByDescending(item => item.IdProducto).ToList()
                .ToPagedList(pageNumber, 6);
            //var model = new ProductoDA();
            //TempData["ListadoDB"] = model.GetProducto();
            //TempData["ListadoDB"] = productoDA.GetProducto();
            return View(informacionDB);
        }

        public IActionResult Create()
        {
            //var ModUnidadMedida = new UnidadMedidaDA();
            ViewBag.UnidadMedida = unidadMedidaDA.GetUnidadMedida();

            //var ModCategoria = new CategoriaDA();
            ViewBag.Categoria = categoriaDA.GetCategoria();
            return View();
        }

        [HttpPost] //capturamos la informacion del formulario(vista)
        public IActionResult Create(Producto Entidad) //recibimos la informacion del formulario
        {
            Entidad.IdProducto = 0; //por defecto 0
            Entidad.Registro = DateTime.Now; //capturamos la fecha actual
 /*           var ProductoCreate = new ProductoDA();*/ //instanciamos la clase
            var resultado = productoDA.InsertProducto(Entidad); //llamamos al metodo para insertar
            if (resultado > 0) //si el resultado es mayor a 0, se inserto correctamente
            {
                return RedirectToAction("ListadoProducto");
            }
            else
            {
                return View(Entidad);
            }
        }

        //muestra la vista con el registro seleccionado por el usuario


        public IActionResult Edit(int id)
        {
            //Instanciamos las clases de Unidad de Medida y Categoria para cargar los combos
            //var CatDA = new CategoriaDA();

            //Almacenamos en ViewBag la informacion de Categoria y mi método de transporte
            ViewBag.Categoria = categoriaDA.GetCategoria();

            //Instanciamos la clase de Unidad de Medida
            //var UndDA = new UnidadMedidaDA();
            //Almacenamos en ViewBag la informacion de Unidad de Medida y mi método de transporte
            ViewBag.UnidadMedida = unidadMedidaDA.GetUnidadMedida();

            //Instanciamos la clase de ProductoDA para obtener el registro seleccionado
            //var ProdDA = new ProductoDA();
            //Se envia el id al metodo GetIdProducto el mismo que realiza la busqueda de registro seleeccionado
            var model = productoDA.GetIdProducto(id);
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(Producto product)
        {
            product.Modificacion = DateTime.Now; //capturamos la fecha de modificacion
            //var ProductoDA = new ProductoDA(); //instanciamos la clase
            var resultado = productoDA.UpdateProducto(product); //llamamos al metodo para actualizar
            if (resultado) //si el resultado es true, se actualizo correctamente
            {
                return RedirectToAction("ListadoProducto");
            }
            else
            {
                return View(product);
            }
        }

        public IActionResult Details(int id)
        {
            //var ProductDetails = new ProductoDA();
            var model = productoDA.GetIdProducto(id);
            return View(model);
        }
        public IActionResult Delete(int id)
        {
            //var model = new ProductoDA();
            var resultado = productoDA.GetIdProducto(id);
            return View(resultado);
        }

            [HttpPost,ActionName("Delete")]
            public IActionResult DeleteConfirmed(int id)
            {
                //var deleteProducto = new ProductoDA();
                var model = productoDA.DeleteProducto(id);
                return RedirectToAction("ListadoProducto");
            }
    }
}
