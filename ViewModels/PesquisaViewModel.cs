using MusicHub_2DT.Models;

namespace MusicHub_2DT.ViewModels
{
    public class PesquisaViewModel
    {
        public string TermoPesquisado { get; set; }
        public List<Usuario> Artistas { get; set; } = new();
        public List<Musica> Musicas { get; set; } = new();
        public List<Album> Albuns { get; set; } = new();
    }
}