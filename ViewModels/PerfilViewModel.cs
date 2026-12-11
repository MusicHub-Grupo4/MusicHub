using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace MusicHub_2DT.ViewModel;

public class PerfilViewModel
{
    public const string ImagemPadrao = "~/imgs/Foto perfil.svg";
    public const string CapaPadrao = "~/imgs/imagem-de-fundo-1.jpg";

    public int IdUsuario { get; set; }
    public bool EhDono { get; set; }
    public bool Premium { get; set; }

    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(120)]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Informe o nome de usuário.")]
    [RegularExpression(@"^[A-Za-z0-9_.]{3,30}$", ErrorMessage = "Use de 3 a 30 letras, números, _ ou .")]
    public string NomeUsuario { get; set; } = "";

    [StringLength(120)] public string? Status { get; set; }
    [StringLength(35)] public string? Sentimento { get; set; }
    [StringLength(120)] public string? Bio { get; set; }

    public string? EmailMascarado { get; set; }

    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [StringLength(180)]
    public string? NovoEmail { get; set; }

    [Phone(ErrorMessage = "Telefone inválido.")]
    [StringLength(20)]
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
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string? Subtitulo { get; set; }
    public string CaminhoImagem { get; set; } = PerfilViewModel.ImagemPadrao;
}