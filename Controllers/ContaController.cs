using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using alterarSenha.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace alterarSenha.Controllers;
public class ContaController : Controller
{
    [HttpGet]
    public IActionResult MudarSenha() => View(new MudarSenhaViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult MudarSenha(MudarSenhaViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // TODO: validar a senha atual e salvar a nova (ex.: UserManager.ChangePasswordAsync ou seu Service/Repository)

        TempData["Mensagem"] = "Senha alterada com sucesso!";
        return RedirectToAction(nameof(MudarSenha));
    }
}