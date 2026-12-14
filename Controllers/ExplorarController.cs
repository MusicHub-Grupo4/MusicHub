using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub_2DT.Data;
using MusicHub_2DT.ViewModel;

namespace MusicHub_2DT.Controllers
{
    public class ExplorarController : Controller
    {
        private readonly AppDbContext _context;

        public ExplorarController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // AJUSTE: confira os nomes dos DbSets e das propriedades nos seus Models
            var vm = new ExplorarViewModel
            {
                Musicas = await _context.Musica
                    .OrderByDescending(m => m.IdMusica)
                    .Take(12)
                    .Select(m => new CartaoViewModel
                    {
                        Id = m.IdMusica,
                        Titulo = m.Titulo,
                        Subtitulo = m.Album != null ? m.Album.Nome : "Single",
                        ImagemUrl = m.Album != null ? m.Album.CapaUrl : null
                    })
                    .ToListAsync(),

                Playlists = await _context.Playlist
                    .OrderByDescending(p => p.IdPlaylist)
                    .Take(12)
                    .Select(p => new CartaoViewModel
                    {
                        Id = p.IdPlaylist,
                        Titulo = p.Nome,
                        ImagemUrl = p.CapaUrl
                    })
                    .ToListAsync(),

                Albuns = await _context.Album
                    .OrderByDescending(a => a.IdAlbum)
                    .Take(12)
                    .Select(a => new CartaoViewModel
                    {
                        Id = a.IdAlbum,
                        Titulo = a.Nome,
                        ImagemUrl = a.CapaUrl
                    })
                    .ToListAsync(),


                    Artistas = await _context.Usuario
                    .Where(a => a.NivelAcesso == 1)
                    .OrderByDescending(a => a.IdUsuario)
                    .Take(12)
                    .Select(a => new CartaoViewModel
                    {
                        Id = a.IdUsuario,
                        Titulo = a.Nome,
                        ImagemUrl = a.FotoUrl
                    })
                    .ToListAsync()
            };

            return View(vm);
        }
    }
}