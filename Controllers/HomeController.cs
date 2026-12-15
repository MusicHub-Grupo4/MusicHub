using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MusicHub_2DT.Models;

namespace MusicHub_2DT.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole("Administrador"))
            {
                return RedirectToAction("Listagem", "Usuario");
            }

            // Tanto Artista quanto Usuario comum seguem para a mesma tela padrão
            return RedirectToAction("Index", "Explorar");
        }

        // Visitante deslogado vê a Home pública
        return View();
    }

    public IActionResult Album()
    {
        return View();
    }
    
    public IActionResult Planos()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
