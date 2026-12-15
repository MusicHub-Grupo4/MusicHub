
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub_2DT.Data;
using MusicHub_2DT.Models;
using MusicHub_2DT.ViewModels;

namespace MusicHub_2DT.Controllers;

[Authorize(Roles = "Artista,Administrador")]
public class CadastrarMusicaController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public CadastrarMusicaController(
        AppDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = new CadastrarMusicaViewModel();

        await CarregarGeneros(model);

        return View("~/Views/Usuario/cadastrar-musica.cshtml", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CadastrarMusicaViewModel model)
    {
        var idUsuarioTexto = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(idUsuarioTexto, out int idUsuario))
            return Unauthorized();

        if (model.TipoAlbum != "Album" && model.TipoAlbum != "Single")
            ModelState.AddModelError("TipoAlbum", "Selecione Álbum ou Single.");

        if (model.Capa == null || model.Capa.Length == 0)
            ModelState.AddModelError("Capa", "Selecione uma capa.");
        else if (!ExtensaoPermitida(model.Capa, true))
            ModelState.AddModelError("Capa", "Formato de imagem inválido.");

        if (model.Faixas == null || model.Faixas.Count == 0)
            ModelState.AddModelError("Faixas", "Adicione pelo menos uma faixa.");

        if (model.TipoAlbum == "Single" &&
            model.Faixas != null &&
            model.Faixas.Count != 1)
            ModelState.AddModelError("Faixas", "Um Single deve ter apenas uma música.");

        if (model.Faixas != null)
        {
            foreach (var faixa in model.Faixas)
            {
                if (model.TipoAlbum == "Album" &&
                    string.IsNullOrWhiteSpace(faixa.Nome))
                    ModelState.AddModelError("Faixas", "Informe o nome de todas as músicas.");

                if (faixa.IdGenero <= 0 ||
                    !await _context.Genero.AnyAsync(g => g.IdGenero == faixa.IdGenero))
                    ModelState.AddModelError("Faixas", "Selecione um gênero válido.");

                if (faixa.DuracaoSegundos <= 0)
                    ModelState.AddModelError("Faixas", "Informe uma duração válida.");

                if (faixa.Audio == null || faixa.Audio.Length == 0)
                    ModelState.AddModelError("Faixas", "Selecione o áudio de todas as músicas.");
                else if (!ExtensaoPermitida(faixa.Audio, false))
                    ModelState.AddModelError("Faixas", "Formato de áudio inválido.");
            }
        }

        if (!ModelState.IsValid)
        {
            await CarregarGeneros(model);
            return View("~/Views/Usuario/cadastrar-musica.cshtml", model);
        }

        var capaUrl = await SalvarArquivoAsync(model.Capa!, "capas");

        await using var transacao = await _context.Database.BeginTransactionAsync();

        int? idAlbum = null;

        if (model.TipoAlbum == "Album")
        {
            var album = new Album
            {
                IdUsuario = idUsuario,
                Nome = model.Titulo,
                CapaUrl = capaUrl,
                DataLancamento = DateOnly.FromDateTime(DateTime.Today)
            };

            _context.Album.Add(album);
            await _context.SaveChangesAsync();

            idAlbum = album.IdAlbum;
        }

        for (int i = 0; i < model.Faixas.Count; i++)
        {
            var faixa = model.Faixas[i];

            var audioUrl = await SalvarArquivoAsync(faixa.Audio!, "audios");

            var musica = new Musica
            {
                IdUsuario = idUsuario,
                IdGenero = faixa.IdGenero,
                IdAlbum = idAlbum,
                Titulo = model.TipoAlbum == "Single"
                    ? model.Titulo
                    : faixa.Nome!,
                DuracaoSegundos = faixa.DuracaoSegundos,
                NumeroFaixa = model.TipoAlbum == "Album" ? i + 1 : null,
                ArquivoAudioUrl = audioUrl,
                CapaUrl = capaUrl,
                DataPublicacao = DateTime.Now
            };

            _context.Musica.Add(musica);
        }

        await _context.SaveChangesAsync();
        await transacao.CommitAsync();

        TempData["Mensagem"] = model.TipoAlbum == "Album"
            ? "Álbum publicado com sucesso!"
            : "Single publicado com sucesso!";

        return RedirectToAction("Index", "Home");
    }

    private async Task CarregarGeneros(CadastrarMusicaViewModel model)
    {
        model.Generos = await _context.Genero
            .OrderBy(g => g.Nome)
            .ToListAsync();
    }

    private static bool ExtensaoPermitida(IFormFile arquivo, bool imagem)
    {
        var extensao = Path.GetExtension(arquivo.FileName).ToLowerInvariant();

        string[] extensoesImagem = { ".jpg", ".jpeg", ".png", ".webp" };
        string[] extensoesAudio = { ".mp3", ".wav", ".ogg", ".m4a" };

        return imagem
            ? extensoesImagem.Contains(extensao)
            : extensoesAudio.Contains(extensao);
    }

    private async Task<string> SalvarArquivoAsync(IFormFile arquivo, string pasta)
    {
        var extensao = Path.GetExtension(arquivo.FileName).ToLowerInvariant();
        var nomeArquivo = $"{Guid.NewGuid()}{extensao}";

        var caminhoPasta = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            pasta
        );

        Directory.CreateDirectory(caminhoPasta);

        var caminhoCompleto = Path.Combine(caminhoPasta, nomeArquivo);

        using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
        {
            await arquivo.CopyToAsync(stream);
        }

        return $"/uploads/{pasta}/{nomeArquivo}";
    }
}
