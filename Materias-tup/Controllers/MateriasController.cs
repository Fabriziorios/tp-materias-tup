using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Materias_tup.Models;

namespace Materias_tup.Controllers
{
    public class MateriasController : Controller
    {
        private readonly AppDbContext _context;

        public MateriasController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var materias = _context.Materias
                .Include(m => m.Profesor)
                .Include(m => m.Alumnos)
                .ToList();
            return View(materias);
        }

        public IActionResult Detalle(int id)
        {
            var materia = _context.Materias
                .Include(m => m.Profesor)
                .In