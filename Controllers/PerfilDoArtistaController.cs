using Microsoft.AspNetCore.Mvc;

namespace MusicHub_2DT.Controllers;

public class PerfilDoArtistaController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Home/perfilDoArtista.cshtml");
    }
}