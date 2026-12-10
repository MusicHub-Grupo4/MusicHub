using System.ComponentModel.DataAnnotations;

namespace MusicHub_2DT.ViewModel;

public class CadastroViewModel
{
    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(180, ErrorMessage = "O e-mail pode ter no máximo 180 caracteres.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Informe o nome de usuário.")]
    [StringLength(120, ErrorMessage = "O nome pode ter no máximo 120 caracteres.")]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Crie uma senha.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter de 6 a 100 caracteres.")]
    public string Senha { get; set; } = "";

    [Required(ErrorMessage = "Confirme a senha.")]
    [Compare("Senha", ErrorMessage = "As senhas não coincidem.")]
    public string ConfirmarSenha { get; set; } = "";

    [Required(ErrorMessage = "Informe a data de nascimento.")]
    public DateOnly? DataNascimento { get; set; }

    public bool SerArtista { get; set; }
}