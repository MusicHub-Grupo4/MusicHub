using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub_2DT.Data;
using MusicHub_2DT.ViewModel;

namespace MusicHub_2DT.Controllers;

[Authorize]
public class PerfilController : Controller
{
    private static readonly string[] Extensoes = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long TamanhoMaximo = 5 * 1024 * 1024;

    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public PerfilController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    private int? ObterIdLogado()
    {
        string? valor = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(valor, out int id) ? id : null;
    }

    // =========================================
    // VER PERFIL  (/Perfil  ou  /Perfil/Index/5)
    // =========================================

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Index(int? id)
    {
        int? idLogado = User.Identity?.IsAuthenticated == true ? ObterIdLogado() : null;
        int? alvo = id ?? idLogado;

        if (alvo == null)
        {
            return RedirectToAction("Index", "Login");
        }

        bool dono = alvo == idLogado;
        var model = await MontarPerfil(alvo.Value, apenasPublicas: !dono);

        if (model == null)
        {
            return NotFound("Perfil não encontrado.");
        }

        model.EhDono = dono;

        return View(model);
    }

    // =========================================
    // CONFIGURAR PERFIL - GET
    // =========================================

    [HttpGet]
    public async Task<IActionResult> Configuracao()
    {
        int? idLogado = ObterIdLogado();
        if (idLogado == null)
        {
            return RedirectToAction("Index", "Login");
        }

        var model = await MontarPerfil(idLogado.Value, apenasPublicas: false);

        return model == null ? NotFound("Usuário não encontrado.") : View(model);
    }

    // =========================================
    // CONFIGURAR PERFIL - POST
    // =========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Configuracao(PerfilViewModel model)
    {
        int? idLogado = ObterIdLogado();
        if (idLogado == null)
        {
            return RedirectToAction("Index", "Login");
        }

        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(u => u.IdUsuario == idLogado.Value);

        if (usuario == null)
        {
            return NotFound("Usuário não encontrado.");
        }

        if (model.Foto != null && !ImagemValida(model.Foto))
        {
            ModelState.AddModelError(nameof(model.Foto), "Use uma imagem JPG, PNG ou WEBP de até 5 MB.");
        }

        if (!string.IsNullOrWhiteSpace(model.NovoEmail) &&
            await _context.Usuario.AnyAsync(u => u.Email == model.NovoEmail.Trim() && u.IdUsuario != usuario.IdUsuario))
        {
            ModelState.AddModelError(nameof(model.NovoEmail), "Este e-mail já está cadastrado.");
        }

        if (!ModelState.IsValid)
        {
            var atual = await MontarPerfil(usuario.IdUsuario, apenasPublicas: false);

            if (atual != null)
            {
                model.EmailMascarado = atual.EmailMascarado;
                model.CaminhoFoto = atual.CaminhoFoto;
                model.Playlists = atual.Playlists;
                model.Artistas = atual.Artistas;
                model.Albuns = atual.Albuns;
            }

            return View(model);
        }

        // Atualiza apenas as colunas que realmente existem na tabela Usuario
        usuario.Nome = model.Nome.Trim();
        usuario.Biografia = Limpar(model.Bio);

        if (!string.IsNullOrWhiteSpace(model.NovoEmail))
        {
            usuario.Email = model.NovoEmail.Trim();
        }

        if (model.Foto != null)
        {
            usuario.FotoUrl = await SalvarImagem(model.Foto);
        }

       await _context.SaveChangesAsync();

       TempData["Sucesso"] = "";

// Troque esta linha:
// return RedirectToAction(nameof(Configuracao));

// Por esta:
  return RedirectToAction(nameof(Index));
    }

    // =========================================
    // MÉTODOS AUXILIARES
    // =========================================

    private async Task<PerfilViewModel?> MontarPerfil(int id, bool apenasPublicas)
    {
        var u = await _context.Usuario.AsNoTracking()
            .FirstOrDefaultAsync(x => x.IdUsuario == id && x.Ativo);

        if (u == null)
        {
            return null;
        }

        string padrao = PerfilViewModel.ImagemPadrao;

        return new PerfilViewModel
        {
            IdUsuario = u.IdUsuario,
            Premium = u.IdPlano == 1,
            Nome = u.Nome,
            NomeUsuario = u.Nome, // Usa o próprio Nome para manter compatibilidade com a View
            Bio = u.Biografia,
            EmailMascarado = MascararEmail(u.Email),
            CaminhoFoto = u.FotoUrl,

      // Lista vazia para não consultar a tabela Playlist inexistente no banco local
        Playlists = new List<ItemPerfil>()
        };
    }

    private static string? Limpar(string? texto)
        => string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

    private static string MascararEmail(string email)
    {
        int arroba = email.IndexOf('@');
        return arroba < 2 ? email : email[0] + "***" + email[arroba - 1] + email[arroba..];
    }

    private static bool ImagemValida(IFormFile arquivo)
        => arquivo.Length > 0 &&
           arquivo.Length <= TamanhoMaximo &&
           Extensoes.Contains(Path.GetExtension(arquivo.FileName).ToLowerInvariant());

    private async Task<string> SalvarImagem(IFormFile arquivo)
    {
        string pasta = Path.Combine(_env.WebRootPath, "uploads", "perfil");
        Directory.CreateDirectory(pasta);

        string nome = Guid.NewGuid() + Path.GetExtension(arquivo.FileName).ToLowerInvariant();

        using var stream = new FileStream(Path.Combine(pasta, nome), FileMode.Create);
        await arquivo.CopyToAsync(stream);

        return "~/uploads/perfil/" + nome;
    }
}