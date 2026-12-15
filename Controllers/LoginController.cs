using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub_2DT.Data;
using MusicHub_2DT.Models;
using MusicHub_2DT.ViewModel;

namespace MusicHub_2DT.Controllers;

public class LoginController : Controller
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public LoginController(
        AppDbContext context,
        IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    // =========================================
    // LOGIN - GET
    // =========================================

    [HttpGet]
    public IActionResult Index(string? returnUrl)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole("Administrador"))
            {
                return RedirectToAction("Listagem", "Usuario");
            }

            return RedirectToAction("Index", "Plano");
        }

        // Guarda a página que o usuário tentou abrir antes de logar
        ViewBag.ReturnUrl = returnUrl;

        return View(new LoginViewModel());
    }

    // =========================================
    // LOGIN - POST
    // =========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(LoginViewModel model, string? returnUrl)
    {
        ViewBag.ReturnUrl = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Só contas ativas podem entrar
        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(u => u.Email == model.Email && u.Ativo);

        bool senhaCorreta = false;

        if (usuario != null)
        {
            try
            {
                var resultado = _passwordHasher.VerifyHashedPassword(
                    usuario, usuario.Senha, model.Senha);

                senhaCorreta = resultado != PasswordVerificationResult.Failed;
            }
            catch (FormatException)
            {
                // Senha salva sem hash no banco: não é aceita
                senhaCorreta = false;
            }
        }

        // Mesma mensagem para e-mail ou senha errados (não revela qual errou)
        if (usuario == null || !senhaCorreta)
        {
            ModelState.AddModelError("", "E-mail ou senha incorretos.");
            return View(model);
        }

        // O nome do perfil precisa ser igual ao usado no [Authorize(Roles = "...")]
        string perfil = usuario.NivelAcesso switch
        {
            2 => "Administrador",
            1 => "Artista",
            0 => "Usuario"
        };

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Role, perfil),
            new Claim("FotoUrl", usuario.FotoUrl ?? ""),
            new Claim("IdPlano", usuario.IdPlano.ToString())
        };

        var identidade = new ClaimsIdentity(
            claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identidade));

        // Redireciona conforme o perfil do usuário
        if (perfil == "Administrador")
        {
            return RedirectToAction("Listagem", "Usuario");
        }

         return RedirectToAction("Index", "Explorar");
    }

    // =========================================
    // SAIR
    // =========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sair()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index");
    }

    // =========================================
    // ACESSO NEGADO
    // =========================================

    [HttpGet]
    public IActionResult AcessoNegado()
    {
        return View();
    }
}