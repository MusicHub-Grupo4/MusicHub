using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

// Ajuste o namespace para o do seu projeto (e importe-o no _ViewImports.cshtml)
public class PerfilViewModel
{
    [Required(ErrorMessage = "Informe o nome.")]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Informe o nome de usuário.")]
    public string NomeUsuario { get; set; } = "";

    [StringLength(120)]
    public string? Status { get; set; }

    [StringLength(35)]
    public string? Sentimento { get; set; }

    [StringLength(120)]
    public string? Bio { get; set; }

    // Somente exibição, ex.: j***5@gmail.com
    public string? EmailMascarado { get; set; }

    // Em branco = mantém o e-mail atual
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    public string? NovoEmail { get; set; }

    [Phone(ErrorMessage = "Telefone inválido.")]
    public string? Telefone { get; set; }

    public IFormFile? Foto { get; set; }
    public IFormFile? Capa { get; set; }
    public string? CaminhoFoto { get; set; }
    public string? CaminhoCapa { get; set; }

    public string? MusicaTitulo { get; set; }
    public string? MusicaArtista { get; set; }
    public string? MusicaCapa { get; set; }

    public string? LinkX { get; set; }
    public string? LinkTikTok { get; set; }
    public string? LinkPinterest { get; set; }
    public string? LinkInstagram { get; set; }

    public List<ItemPerfil> Playlists { get; set; } = new();
    public List<ItemPerfil> Artistas { get; set; } = new();
    public List<ItemPerfil> Albuns { get; set; } = new();
}

public class ItemPerfil
{
    public string Nome { get; set; } = "";
    public string CaminhoImagem { get; set; } = "";
}