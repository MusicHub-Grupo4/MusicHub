using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
namespace alterarSenha.Models;

public class MudarSenhaViewModel
{
    [Required(ErrorMessage = "Informe sua senha atual.")]
    [DataType(DataType.Password)]
    public string SenhaAtual { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a nova senha.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Use pelo menos 8 caracteres.")]
    [RegularExpression(@"^(?=.*\d)(?=.*[^A-Za-z0-9]).+$", ErrorMessage = "Inclua número e símbolo.")]
    [DataType(DataType.Password)]
    public string NovaSenha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirme a nova senha.")]
    [Compare(nameof(NovaSenha), ErrorMessage = "As senhas não coincidem.")]
    [DataType(DataType.Password)]
    public string ConfirmarSenha { get; set; } = string.Empty;
}