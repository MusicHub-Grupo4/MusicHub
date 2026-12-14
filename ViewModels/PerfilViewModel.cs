using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace MusicHub_2DT.ViewModel;

public class PerfilViewModel
{
    public const string CapaPadrao = "~/imgs/imagem-de-fundo-1.jpg";
    public const string CapaPlaylistPadrao = "~/imgs/playlist-padrao.jpg"; // Caso tenha capa padrão para playlist

    public int IdUsuario { get; set; }
    public bool EhDono { get; set; }
    public bool Premium { get; set; }

    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(120)]
    public string Nome { get; set; } = "";

    [StringLength(120)]
    public string? Bio { get; set; }

    public string? EmailMascarado { get; set; }

    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [StringLength(180)]
    public string? NovoEmail { get; set; }

    [Phone(ErrorMessage = "Telefone inválido.")]
    [StringLength(20)]
    public string? Telefone { get; set; }

    public IFormFile? Foto { get; set; }
    public string? CaminhoFoto { get; set; }
    public string? CaminhoCapa { get; set; }

    public string? MusicaTitulo { get; set; }
    public string? MusicaArtista { get; set; }
    public string? MusicaCapa { get; set; }

    public List<ItemPerfil> Playlists { get; set; } = new();

    public bool TemFoto =>
        !string.IsNullOrWhiteSpace(CaminhoFoto) &&
        !CaminhoFoto.Contains("semFoto.jpg", StringComparison.OrdinalIgnoreCase);

    public string Iniciais
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Nome)) return "?";
            var partes = Nome.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return partes.Length >= 2
                ? $"{partes[0][0]}{partes[^1][0]}".ToUpper()
                : partes[0][..Math.Min(2, partes[0].Length)].ToUpper();
        }
    }
}

public class ItemPerfil
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string? Subtitulo { get; set; }
    public string CaminhoImagem { get; set; } = PerfilViewModel.CapaPlaylistPadrao;
    public bool Selecionado { get; set; }
}