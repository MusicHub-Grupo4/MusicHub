using MusicHub_2DT.Models;

namespace MusicHub_2DT.ViewModels;

public class AlbumViewModel
{
    public Album Album { get; set; } = null!;
 
    public Usuario Artista { get; set; } = null!;

    public List<Musica> Musicas { get; set; } = new();
 
    public List<Album> OutrosAlbuns { get; set; } = new();
}