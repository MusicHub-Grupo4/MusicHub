
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub_2DT.Data;
using MusicHub_2DT.Models;

namespace MusicHub_2DT.Controllers;

[Authorize(Roles = "Administrador")]
public class UsuarioController : Controller
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuarioController(
        AppDbContext context,
        IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    // =========================================
    // LISTAR USUARIOS
    // =========================================

    [HttpGet]
    public async Task<IActionResult> Index(
        string? busca,
        byte? nivelAcesso,
        int? idPlano,
        bool? ativo)
    {
        var consulta = _context.Usuario.AsQueryable();

        // Pesquisa por nome ou e-mail
        if (!string.IsNullOrWhiteSpace(busca))
        {
            consulta = consulta.Where(u =>
                u.Nome.Contains(busca) ||
                u.Email.Contains(busca));
        }

        // Filtro por nível de acesso
        if (nivelAcesso.HasValue)
        {
            consulta = consulta.Where(u =>
                u.NivelAcesso == nivelAcesso.Value);
        }

        // Filtro por plano
        if (idPlano.HasValue)
        {
            consulta = consulta.Where(u =>
                u.IdPlano == idPlano.Value);
        }

        // Filtro por situação da conta
        if (ativo.HasValue)
        {
            consulta = consulta.Where(u =>
                u.Ativo == ativo.Value);
        }

        ViewBag.Busca = busca;
        ViewBag.NivelAcesso = nivelAcesso;
        ViewBag.IdPlano = idPlano;
        ViewBag.Ativo = ativo;

        var usuarios = await consulta
            .OrderBy(u => u.Nome)
            .ToListAsync();

        return View(usuarios);
    }

    // =========================================
    // CADASTRAR USUARIO - GET
    // =========================================

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Cadastrar()
    {
        return View(new Usuario());
    }

    // =========================================
    // CADASTRAR USUARIO - POST
    // =========================================

    [HttpPost]
[AllowAnonymous]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Cadastrar(
    [Bind("Nome,Email,Senha,DataNascimento,NivelAcesso")]
    Usuario model,
    string ConfirmarSenha)
{
    if (model.Senha != ConfirmarSenha)
    {
        ModelState.AddModelError(
            "Senha",
            "As senhas não coincidem."
        );
    }

    ModelState.Remove("IdPlanoNavigation");

    if (!ModelState.IsValid)
    {
        return View(model);
    }

    bool emailExiste = await _context.Usuario
        .AnyAsync(u => u.Email == model.Email);

    if (emailExiste)
    {
        ModelState.AddModelError(
            "Email",
            "Este e-mail já está cadastrado."
        );

        return View(model);
    }

    Usuario usuario = new Usuario
    {
        Nome = model.Nome,
        Email = model.Email,
        DataNascimento = model.DataNascimento,
        NivelAcesso = model.NivelAcesso == 1 ? (byte)1 : (byte)0,
        IdPlano = 0,
        Ativo = true,
        DataCadastro = DateTime.Now
    };

    usuario.Senha = _passwordHasher.HashPassword(
        usuario,
        model.Senha
    );

    _context.Usuario.Add(usuario);

    await _context.SaveChangesAsync();

    TempData["Sucesso"] = "Usuário cadastrado com sucesso!";

    return RedirectToAction("Index");
}

    // =========================================
    // EDITAR USUARIO - GET
    // =========================================

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
        {
            return NotFound("Usuário não encontrado.");
        }

        // Não envia o hash atual para o formulário
        usuario.Senha = string.Empty;

        return View(usuario);
    }

    // =========================================
    // EDITAR USUARIO - POST
    // =========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(
        [Bind("IdUsuario,Nome,Email,Senha,DataNascimento,NivelAcesso,IdPlano,Biografia,FotoUrl,Ativo")]
        Usuario model)
    {
        ModelState.Remove("IdPlanoNavigation");

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Busca o usuário original no banco
        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(u => u.IdUsuario == model.IdUsuario);

        if (usuario == null)
        {
            return NotFound("Usuário não encontrado.");
        }

        // Verifica se o e-mail já pertence a outro usuário
        bool emailExiste = await _context.Usuario
            .AnyAsync(u =>
                u.Email == model.Email &&
                u.IdUsuario != model.IdUsuario);

        if (emailExiste)
        {
            ModelState.AddModelError(
                "Email",
                "Este e-mail já está cadastrado.");

            return View(model);
        }

        // Atualiza os dados
        usuario.Nome = model.Nome;
        usuario.Email = model.Email;
        usuario.DataNascimento = model.DataNascimento;
        usuario.NivelAcesso = model.NivelAcesso;
        usuario.IdPlano = model.IdPlano;
        usuario.Biografia = model.Biografia;
        usuario.FotoUrl = model.FotoUrl;
        usuario.Ativo = model.Ativo;

        // Só altera a senha se uma nova senha for informada
        if (!string.IsNullOrWhiteSpace(model.Senha))
        {
            usuario.Senha = _passwordHasher.HashPassword(
                usuario,
                model.Senha
            );
        }

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Usuário atualizado com sucesso!";

        return RedirectToAction("Index");
    }

    // =========================================
    // EXCLUIR USUARIO
    // =========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
        {
            return NotFound("Usuário não encontrado.");
        }

        // Impede excluir a própria conta
        var idUsuarioLogado = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (idUsuarioLogado == id.ToString())
        {
            TempData["Erro"] = "Você não pode desativar sua própria conta.";

            return RedirectToAction("Index");
        }

        // Exclusão lógica
        usuario.Ativo = false;

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Usuário desativado com sucesso!";

        return RedirectToAction("Index");
    }
}
