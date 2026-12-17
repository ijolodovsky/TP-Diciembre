using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PrimerProyecto.Models;

namespace PrimerProyecto.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        BD bd = new BD();
        ViewBag.lista = bd.ObtenerBicicletas();

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [HttpPost]
    public IActionResult CrearAlquiler(string nombre, int Id, int cantHoras)
    {
        BD bd = new BD();

        // ===== PARTE 2c =====
        // 1. Traer la bicicleta con bd.ObtenerBicicleta(Id)
        // 2. Si esta disponible: registrar el alquiler y marcarla como no disponible
        // 3. Si NO esta disponible: guardar un mensaje en ViewBag.mensaje,
        //    volver a cargar ViewBag.lista y devolver View("Index")

        bd.AgregarAlquiler(nombre, Id, cantHoras);
        return RedirectToAction("Index");
    }

    // ===== OPCIONAL (si te sobra tiempo): escribir la accion Alquileres() =====
    // Tiene que traer los alquileres de la base, mandarlos a la vista
    // en ViewBag.alquileres y devolver la vista Alquileres.cshtml (ya esta hecha)


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
