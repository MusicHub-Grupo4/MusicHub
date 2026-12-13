
using MusicHub_2DT.Models;

namespace MusicHub_2DT.ViewModels;

public class PerfilDoArtistaViewModel
{
    public Usuario Artista { get; set; } = null!;

    public List<Album> Albuns { get; set; } = new();

    public List<Musica> Musicas { get; set; } = new();
}
