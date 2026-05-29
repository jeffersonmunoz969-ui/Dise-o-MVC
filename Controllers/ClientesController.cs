using System.Web.Mvc;
using PRACTICA_MVC.Models;

namespace PRACTICA_MVC.Controllers
{
    public class ClientesController : Controller
    {
        private readonly CapaDatos _db = new CapaDatos();

       
        public ActionResult Index()
        {
            var lista = _db.ListarClientes();
            return View(lista);
        }

        
        public ActionResult Crear()
        {
            var cliente = new Cliente { Estado = true };
            return View(cliente);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                bool resultado = _db.InsertarCliente(cliente);
                if (resultado)
                {
                    TempData["Mensaje"] = "Cliente registrado exitosamente.";
                    TempData["TipoMensaje"] = "success";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Error al guardar el cliente.");
            }
            return View(cliente);
        }

       
        public ActionResult Editar(int id)
        {
            var cliente = _db.ObtenerCliente(id);
            if (cliente == null)
                return HttpNotFound();
            return View(cliente);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                bool resultado = _db.ActualizarCliente(cliente);
                if (resultado)
                {
                    TempData["Mensaje"] = "Cliente actualizado exitosamente.";
                    TempData["TipoMensaje"] = "success";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Error al actualizar el cliente.");
            }
            return View(cliente);
        }

        
        public ActionResult Eliminar(int id)
        {
            var cliente = _db.ObtenerCliente(id);
            if (cliente == null)
                return HttpNotFound();
            return View(cliente);
        }

        
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public ActionResult EliminarConfirmado(int id)
        {
            bool resultado = _db.EliminarCliente(id);
            TempData["Mensaje"] = resultado
                ? "Cliente eliminado exitosamente."
                : "Error al eliminar el cliente.";
            TempData["TipoMensaje"] = resultado ? "danger" : "warning";
            return RedirectToAction("Index");
        }

        
        public ActionResult Detalle(int id)
        {
            var cliente = _db.ObtenerCliente(id);
            if (cliente == null)
                return HttpNotFound();
            return View(cliente);
        }
    }
}
