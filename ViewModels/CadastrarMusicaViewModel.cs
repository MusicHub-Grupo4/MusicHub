using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using MusicHub_2DT.Models;

namespace MusicHub_2DT.ViewModels;

public class CadastrarMusicaViewModel
{
    [Required]
    public string TipoAlbum { get; set; } = "";

    [Required]
    public string Titulo { get; set; } = "";

    [Required]
    public IFormFile? Capa { get; set; }

    public List<FaixaViewModel> Faixas { get; set; } = new()
    {
        new FaixaViewModel()
    };

    public List<Genero> Generos { get; set; } = new();
}

public class FaixaViewModel
{
    public string? Nome { get; set; }

    public int IdGenero { get; set; }

    public int DuracaoSegundos { get; set; }

    public IFormFile? Audio { get; set; }
}