using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub_2DT.Data;
using MusicHub_2DT.ViewModel;
using MusicHub_2DT.ViewModels;

namespace MusicHub_2DT.Controllers
{
    public class ExplorarController : Controller
    {
        private readonly AppDbContext _context;

        public ExplorarController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Pesquisar(string termo)
        {
            if (string.IsNullOrWhiteSpace(termo))
            {
                return RedirectToAction("Index");
            }

            var termoBusca = termo.Trim().ToLower();

            var viewModel = new PesquisaViewModel
            {
                TermoPesquisado = termo.Trim(),

                // 1. Busca Artistas pelo nome
                Artistas = await _context.Usuario
                    .Where(u => u.NivelAcesso == 1 && u.Nome.ToLower().Contains(termoBusca))
                    .ToListAsync(),

                // 2. Busca Músicas pelo título OU pelo nome do artista OU pelo nome do álbum
                Musicas = await _context.Musica
                    .Include(m => m.Album)
                    .Include(m => m.IdUsuarioNavigation)
                    .Where(m => m.Titulo.ToLower().Contains(termoBusca)
                             || m.IdUsuarioNavigation.Nome.ToLower().Contains(termoBusca)
                             || (m.Album != null && m.Album.Nome.ToLower().Contains(termoBusca)))
                    .ToListAsync(),

                // 3. Busca Álbuns pelo nome do álbum OU pelo nome do artista
                Albuns = await _context.Album
                    .Include(a => a.IdUsuarioNavigation)
                    .Where(a => a.Nome.ToLower().Contains(termoBusca)
                             || a.IdUsuarioNavigation.Nome.ToLower().Contains(termoBusca))
                    .ToListAsync()
            };

            return View(viewModel);
        }
        public async Task<IActionResult> Index()
        {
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