
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Cliente.Models;
using System.Collections.Generic;
using System.Linq;

namespace Proyecto_Cliente.Controllers
{
    public class EmpleadosController : Controller
    {
        private readonly AgendaContext _context;

        // Constructor para inyectar el contexto de base de datos
        public EmpleadosController(AgendaContext context)
        {
            _context = context;
        }

        // GET: Empleados
        public IActionResult Index()
        {
            var empleados = _context.Empleados.ToList();
            return View(empleados);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(m => m.Id == id);
            if (empleado == null)
            {
                return NotFound();
            }

            return View(empleado);
        }

        // GET: Empleados/Create
        public IActionResult Create()
        {
            // Ya no se cargan listas aquí porque están hardcodeadas en la vista
            return View();
        }

        // POST: Empleados/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Empleado empleado)
        {
            if (ModelState.IsValid)
            {
                _context.Empleados.Add(empleado);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            // No hace falta recargar listas aquí
            return View(empleado);
        }

        // GET: Empleados/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var empleado = _context.Empleados.Find(id);
            if (empleado == null) return NotFound();

            // Ya no cargamos listas
            return View(empleado);
        }

        // POST: Empleados/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Empleado empleado)
        {
            if (id != empleado.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Empleados.Update(empleado);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(empleado);
        }

        // GET: Empleados/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var empleado = _context.Empleados.Find(id);
            if (empleado == null) return NotFound();

            return View(empleado);
        }

        // POST: Empleados/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var empleado = _context.Empleados.Find(id);
            if (empleado != null)
            {
                _context.Empleados.Remove(empleado);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
