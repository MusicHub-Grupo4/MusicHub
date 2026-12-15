
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub_2DT.Data;
using MusicHub_2DT.ViewModels;

namespace MusicHub_2DT.Controllers;

public class AlbumController : Controller
{
    private readonly AppDbContext _context;

    public AlbumController(AppDbContext context)
        {
            _context = context;
        }
    public async Task<IActionResult> Index(int id)
{
    var album = await _context.Album
        .Include(a => a.IdUsuarioNavigation)
        .Include(a => a.Musica)
        .FirstOrDefaultAsync(a => a.IdAlbum == id);

    if (album == null)
    {
        return NotFound();
    }

    var vm = new AlbumViewModel
    {
        Album = album,
        Artista = album.IdUsuarioNavigation ?? new Models.Usuario { Nome = "Artista Desconhecido" },
        Musicas = album.Musica
            .OrderBy(m => m.NumeroFaixa ?? int.MaxValue)
            .ToList(),
        OutrosAlbuns = await _context.Album
            .Where(a => a.IdUsuario == album.IdUsuario && a.IdAlbum != album.IdAlbum)
            .OrderByDescending(a => a.DataLancamento)
            .Take(6)
            .ToListAsync()
    };

    return View("~/Views/Home/Album.cshtml", vm);
}
}
