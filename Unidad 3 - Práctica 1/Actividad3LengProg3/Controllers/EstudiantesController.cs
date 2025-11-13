using Actividad3LengProg3.Models;
using Microsoft.AspNetCore.Mvc;

namespace Actividad3LengProg3.Controllers
{
    public class EstudiantesController : Controller
    {
        private static List<EstudianteViewModel> listaEstudiantes = new List<EstudianteViewModel>();

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Registrar(EstudianteViewModel estudiante)
        {
            if (ModelState.IsValid)
            {
                if (!listaEstudiantes.Any(e => e.Matricula == estudiante.Matricula))
                {
                    listaEstudiantes.Add(estudiante);
                    TempData["Mensaje"] = "Estudiante registrado correctamente.";
                }
                else
                {
                    TempData["Error"] = "La matrícula ya existe.";
                }
                return RedirectToAction("Lista");
            }
            return View("Index", estudiante);
        }

        public IActionResult Lista()
        {
            return View(listaEstudiantes);
        }

        public IActionResult Editar(string matricula)
        {
            var estudiante = listaEstudiantes.FirstOrDefault(e => e.Matricula == matricula);
            if (estudiante == null)
                return NotFound();

            return View(estudiante);
        }

        [HttpPost]
        public IActionResult Editar(EstudianteViewModel estudiante)
        {
            if (ModelState.IsValid)
            {
                var existente = listaEstudiantes.FirstOrDefault(e => e.Matricula == estudiante.Matricula);
                if (existente != null)
                {
                    existente.Nombre = estudiante.Nombre;
                    existente.Matricula = estudiante.Matricula;
                    existente.Carrera = estudiante.Carrera;
                    existente.Recinto = estudiante.Recinto;
                    existente.Email = estudiante.Email;
                    existente.Celular = estudiante.Celular;
                    existente.Telefono = estudiante.Telefono;
                    existente.Direccion = estudiante.Direccion;
                    existente.Fecha_de_Nacimiento = estudiante.Fecha_de_Nacimiento;
                    existente.Genero = estudiante.Genero;
                    existente.Turno = estudiante.Turno;
                    TempData["Mensaje"] = "Datos actualizados correctamente.";
                }
                return RedirectToAction("Lista");
            }
            return View(estudiante);
        }

        public IActionResult Eliminar(string matricula)
        {
            var estudiante = listaEstudiantes.FirstOrDefault(e => e.Matricula == matricula);
            if (estudiante != null)
            {
                listaEstudiantes.Remove(estudiante);
                TempData["Mensaje"] = "Estudiante eliminado correctamente.";
            }
            return RedirectToAction("Lista");
        }
    }
}
