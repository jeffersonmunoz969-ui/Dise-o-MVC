using System.Web.Mvc;
using PRACTICA_MVC.Models;

namespace PRACTICA_MVC.Controllers
{
    public class ProductosController : Controller
    {
        private readonly CapaDatos _db = new CapaDatos();

        // GET Productos/Index
        public ActionResult Index()
        {
            var lista = _db.ListarProductos();
            return View(lista);
        }

        // GET Productos/Crear
        public ActionResult Crear()
        {
            var producto = new Producto { Estado = true, Stock = 0 };
            return View(producto);
        }

        // POST: Productos/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(Producto producto)
        {
            if (ModelState.IsValid)
            {
                bool resultado = _db.InsertarProducto(producto);
                if (resultado)
                {
                    TempData["Mensaje"] = "Producto registrado exitosamente.";
                    TempData["TipoMensaje"] = "success";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Error al guardar el producto.");
            }
            return View(producto);
        }

        // GET Productos/Editar/5
        public ActionResult Editar(int id)
        {
            var producto = _db.ObtenerProducto(id);
            if (producto == null)
                return HttpNotFound();
            return View(producto);
        }

        // POST Productos/Editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(Producto producto)
        {
            if (ModelState.IsValid)
            {
                bool resultado = _db.ActualizarProducto(producto);
                if (resultado)
                {
                    TempData["Mensaje"] = "Producto actualizado exitosamente.";
                    TempData["TipoMensaje"] = "success";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Error al actualizar el producto.");
            }
            return View(producto);
        }

        // GET Productos/Eliminar/5
        public ActionResult Eliminar(int id)
        {
            var producto = _db.ObtenerProducto(id);
            if (producto == null)
                return HttpNotFound();
            return View(producto);
        }

        // POST Productos/Eliminar
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public ActionResult EliminarConfirmado(int id)
        {
            bool resultado = _db.EliminarProducto(id);
            TempData["Mensaje"] = resultado
                ? "Producto eliminado exitosamente."
                : "Error al eliminar el producto.";
            TempData["TipoMensaje"] = resultado ? "danger" : "warning";
            return RedirectToAction("Index");
        }

        // GET Productos/Detalle/5
        public ActionResult Detalle(int id)
        {
            var producto = _db.ObtenerProducto(id);
            if (producto == null)
                return HttpNotFound();
            return View(producto);
        }
    }
}
