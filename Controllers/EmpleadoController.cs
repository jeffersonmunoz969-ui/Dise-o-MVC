using System;
using System.Web.Mvc;
using PRACTICA_MVC.Models;

namespace PRACTICA_MVC.Controllers
{
    public class EmpleadoController : Controller
    {
        private readonly CapaDatos _db = new CapaDatos();

        // GET Empleado/Index - LISTAR
        public ActionResult Index()
        {
            var lista = _db.ListarEmpleados();
            return View(lista);
        }

        // GET Empleado/Crear - FORMULARIO NUEVO
        public ActionResult Crear()
        {
            var empleado = new Empleado
            {
                FechaIngreso = DateTime.Today,
                Estado = true
            };
            return View(empleado);
        }

        // POST Empleado/Crear - GUARDAR NUEVO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(Empleado empleado)
        {
            if (ModelState.IsValid)
            {
                bool resultado = _db.InsertarEmpleado(empleado);
                if (resultado)
                {
                    TempData["Mensaje"] = "Empleado registrado exitosamente.";
                    TempData["TipoMensaje"] = "success";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Error al guardar el empleado.");
            }
            return View(empleado);
        }

        // GET Empleado/Editar/5 - FORMULARIO EDITAR
        public ActionResult Editar(int id)
        {
            var empleado = _db.ObtenerEmpleado(id);
            if (empleado == null)
                return HttpNotFound();
            return View(empleado);
        }

        // POST Empleado/Editar - GUARDAR CAMBIOS
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(Empleado empleado)
        {
            if (ModelState.IsValid)
            {
                bool resultado = _db.ActualizarEmpleado(empleado);
                if (resultado)
                {
                    TempData["Mensaje"] = "Empleado actualizado exitosamente.";
                    TempData["TipoMensaje"] = "success";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Error al actualizar el empleado.");
            }
            return View(empleado);
        }

        // GET Empleado/Eliminar - CONFIRMAR ELIMINACIÓN
        public ActionResult Eliminar(int id)
        {
            var empleado = _db.ObtenerEmpleado(id);
            if (empleado == null)
                return HttpNotFound();
            return View(empleado);
        }

        // POST Empleado/Eliminar  EJECUTAR ELIMINACIÓN
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public ActionResult EliminarConfirmado(int id)
        {
            bool resultado = _db.EliminarEmpleado(id);
            if (resultado)
            {
                TempData["Mensaje"] = "Empleado eliminado exitosamente.";
                TempData["TipoMensaje"] = "danger";
            }
            else
            {
                TempData["Mensaje"] = "Error al eliminar el empleado.";
                TempData["TipoMensaje"] = "warning";
            }
            return RedirectToAction("Index");
        }

        // GET Empleado/Detalle/5 - VER DETALLE
        public ActionResult Detalle(int id)
        {
            var empleado = _db.ObtenerEmpleado(id);
            if (empleado == null)
                return HttpNotFound();
            return View(empleado);
        }
    }
}
