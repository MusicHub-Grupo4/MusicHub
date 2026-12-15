
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MusicHub_2DT.Data;
using MusicHub_2DT.ViewModel;
using MusicHub_2DT.Models;
using alterarSenha.Models;

namespace MusicHub_2DT.Controllers;

[Authorize]
public class PerfilController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    private static readonly string[] Extensoes = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long TamanhoMaximo = 5 * 1024 * 1024;

    public PerfilController(
        AppDbContext context,
        IWebHostEnvironment env,
        IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _env = env;
        _passwordHasher = passwordHasher;
    }

    private int? ObterIdLogado()
    {
        string? valor = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(valor, out int id) ? id : null;
    }

    // =========================================
    // VER PERFIL (/Perfil ou /Perfil/Index/5)
    // =========================================

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Index(int? id)
    {
        int? idLogado = User.Identity?.IsAuthenticated == true ? ObterIdLogado() : null;
        int? alvo = id ?? idLogado;

        if (alvo == null)
            return RedirectToAction("Index", "Login");

        var model = await MontarPerfil(alvo.Value);

        if (model == null)
            return NotFound("Perfil não encontrado.");

        model.EhDono = alvo == idLogado;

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
            return RedirectToAction("Index", "Login");

        var model = await MontarPerfil(idLogado.Value);

        return model == null
            ? NotFound("Usuário não encontrado.")
            : View(model);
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
            return RedirectToAction("Index", "Login");

        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(u => u.IdUsuario == idLogado.Value);

        if (usuario == null)
            return NotFound("Usuário não encontrado.");

        if (model.Foto != null && !ImagemValida(model.Foto))
        {
            ModelState.AddModelError(
                nameof(model.Foto),
                "Use uma imagem JPG, PNG ou WEBP de até 5 MB.");
        }

        if (!string.IsNullOrWhiteSpace(model.NovoEmail) &&
            await _context.Usuario.AnyAsync(u =>
                u.Email == model.NovoEmail.Trim() &&
                u.IdUsuario != usuario.IdUsuario))
        {
            ModelState.AddModelError(
                nameof(model.NovoEmail),
                "Este e-mail já está cadastrado.");
        }

        if (!ModelState.IsValid)
        {
            var atual = await MontarPerfil(usuario.IdUsuario);

            if (atual != null)
            {
                model.EmailMascarado = atual.EmailMascarado;
                model.CaminhoFoto = atual.CaminhoFoto;
                model.Playlists = atual.Playlists;
            }

            return View(model);
        }

        usuario.Nome = model.Nome.Trim();
        usuario.Biografia = Limpar(model.Bio);

        if (!string.IsNullOrWhiteSpace(model.NovoEmail))
            usuario.Email = model.NovoEmail.Trim();

        if (model.Foto != null)
            usuario.FotoUrl = await SalvarImagem(model.Foto);

        await _context.SaveChangesAsync();

        await AtualizarClaimsUsuario(usuario.Nome, usuario.FotoUrl);

        TempData["Sucesso"] = "Perfil atualizado com sucesso!";

        return RedirectToAction(nameof(Index));
    }

    // =========================================
    // ALTERAR SENHA - GET
    // =========================================

    [HttpGet]
    public IActionResult AlterarSenha()
    {
        return View(new MudarSenhaViewModel());
    }

    // =========================================
    // ALTERAR SENHA - POST
    // =========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AlterarSenha(MudarSenhaViewModel model)
    {
        int? idLogado = ObterIdLogado();

        if (idLogado == null)
            return RedirectToAction("Index", "Login");

        if (!ModelState.IsValid)
            return View(model);

        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(u =>
                u.IdUsuario == idLogado.Value &&
                u.Ativo);

        if (usuario == null)
            return NotFound("Usuário não encontrado.");

        // Verifica a senha atual
        PasswordVerificationResult resultado;

        try
        {
            resultado = _passwordHasher.VerifyHashedPassword(
                usuario,
                usuario.Senha,
                model.SenhaAtual);
        }
        catch (FormatException)
        {
            resultado = PasswordVerificationResult.Failed;
        }

        if (resultado == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(
                nameof(model.SenhaAtual),
                "A senha atual está incorreta.");

            return View(model);
        }

        // Impede reutilizar a senha atual
        if (model.SenhaAtual == model.NovaSenha)
        {
            ModelState.AddModelError(
                nameof(model.NovaSenha),
                "A nova senha deve ser diferente da senha atual.");

            return View(model);
        }

        // Gera o hash da nova senha
        usuario.Senha = _passwordHasher.HashPassword(
            usuario,
            model.NovaSenha);

        // Salva a nova senha no banco
        await _context.SaveChangesAsync();

        TempData["Mensagem"] = "Senha alterada com sucesso!";

        return RedirectToAction(nameof(AlterarSenha));
    }

    // =========================================
    // ESCOLHER PLAYLISTS DO PERFIL - GET
    // =========================================

    [HttpGet]
    public async Task<IActionResult> Escolher()
    {
        int? idLogado = ObterIdLogado();

        if (idLogado == null)
            return RedirectToAction("Index", "Login");

        var playlists = await _context.Playlist
            .AsNoTracking()
            .Where(p => p.IdUsuario == idLogado.Value)
            .OrderByDescending(p => p.DataCriacao)
            .Select(p => new ItemPerfil
            {
                Id = p.IdPlaylist,
                Nome = p.Nome,
                Subtitulo = p.PlaylistMusica.Count == 1
                    ? "1 música"
                    : $"{p.PlaylistMusica.Count} músicas",
                CaminhoImagem = string.IsNullOrWhiteSpace(p.CapaUrl)
                    ? PerfilViewModel.CapaPlaylistPadrao
                    : p.CapaUrl,
                Selecionado = p.Publica
            })
            .ToListAsync();

        return View(playlists);
    }

    // =========================================
    // SALVAR PLAYLISTS DO PERFIL - POST
    // =========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SalvarPlaylists(List<int>? playlistsSelecionadas)
    {
        int? idLogado = ObterIdLogado();

        if (idLogado == null)
            return RedirectToAction("Index", "Login");

        playlistsSelecionadas ??= new List<int>();

        var playlistsUsuario = await _context.Playlist
            .Where(p => p.IdUsuario == idLogado.Value)
            .ToListAsync();

        foreach (var playlist in playlistsUsuario)
        {
            playlist.Publica = playlistsSelecionadas.Contains(playlist.IdPlaylist);
        }

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Playlists do perfil atualizadas!";

        return RedirectToAction(nameof(Configuracao));
    }

    // =========================================
    // MÉTODOS AUXILIARES
    // =========================================

    private async Task<PerfilViewModel?> MontarPerfil(int id)
    {
        var u = await _context.Usuario
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.IdUsuario == id && x.Ativo);

        if (u == null)
            return null;

        var playlists = await _context.Playlist
            .AsNoTracking()
            .Where(p => p.IdUsuario == id && p.Publica)
            .OrderByDescending(p => p.DataCriacao)
            .Select(p => new ItemPerfil
            {
                Id = p.IdPlaylist,
                Nome = p.Nome,
                CaminhoImagem = string.IsNullOrWhiteSpace(p.CapaUrl)
                    ? PerfilViewModel.CapaPlaylistPadrao
                    : p.CapaUrl
            })
            .ToListAsync();

        return new PerfilViewModel
        {
            IdUsuario = u.IdUsuario,
            Premium = u.IdPlano == 1,
            Nome = u.Nome,
            Bio = u.Biografia,
            EmailMascarado = MascararEmail(u.Email),
            CaminhoFoto = u.FotoUrl,
            Playlists = playlists
        };
    }

    private async Task AtualizarClaimsUsuario(string nome, string? fotoUrl)
    {
        if (User.Identity is not ClaimsIdentity identity)
            return;

        var claimNome = identity.FindFirst(ClaimTypes.Name);

        if (claimNome != null)
            identity.RemoveClaim(claimNome);

        identity.AddClaim(new Claim(ClaimTypes.Name, nome));

        var claimFoto = identity.FindFirst("FotoUrl");

        if (claimFoto != null)
            identity.RemoveClaim(claimFoto);

        if (!string.IsNullOrWhiteSpace(fotoUrl))
            identity.AddClaim(new Claim("FotoUrl", fotoUrl));

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));
    }

    private static string? Limpar(string? texto)
        => string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

    private static string MascararEmail(string email)
    {
        int arroba = email.IndexOf('@');

        return arroba < 2
            ? email
            : email[0] + "***" + email[arroba - 1] + email[arroba..];
    }

    private static bool ImagemValida(IFormFile arquivo)
        => arquivo.Length > 0 &&
           arquivo.Length <= TamanhoMaximo &&
           Extensoes.Contains(
               Path.GetExtension(arquivo.FileName).ToLowerInvariant());

    private async Task<string> SalvarImagem(IFormFile arquivo)
    {
        string pasta = Path.Combine(
            _env.WebRootPath,
            "uploads",
            "perfil");

        Directory.CreateDirectory(pasta);

        string nome = Guid.NewGuid() +
            Path.GetExtension(arquivo.FileName).ToLowerInvariant();

        using var stream = new FileStream(
            Path.Combine(pasta, nome),
            FileMode.Create);

        await arquivo.CopyToAsync(stream);

        return "~/uploads/perfil/" + nome;
    }
}
