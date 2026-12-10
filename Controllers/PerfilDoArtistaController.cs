
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub_2DT.Data;
using MusicHub_2DT.ViewModels;

namespace MusicHub_2DT.Controllers;

public class PerfilDoArtistaController : Controller
{
    private readonly AppDbContext _context;

    public PerfilDoArtistaController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int id)
    {
        var artista = await _context.Usuario
            .Include(u => u.Album)
            .Include(u => u.Musica)
            .FirstOrDefaultAsync(u => u.IdUsuario == id && u.NivelAcesso == 1);

        if (artista == null)
        {
            return NotFound();
        }
        
var viewModel = new PerfilDoArtistaViewModel
        {
            Artista = artista,
            Albuns = artista.Album.ToList(),
            Musicas = artista.Musica.Take(5).ToList()
        };

        return View("~/Views/Home/perfilDoArtista.cshtml", viewModel);
    }
}
