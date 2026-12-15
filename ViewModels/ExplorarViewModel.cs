
namespace MusicHub_2DT.ViewModel
{
    // Um cartão genérico: serve para música, álbum ou playlist
    public class CartaoViewModel
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = "";
        public string? Subtitulo { get; set; }
        public string? ImagemUrl { get; set; }

        // Endereço do arquivo de áudio
        public string? ArquivoAudioUrl { get; set; }
    }

    // Dados da tela inteira
    public class ExplorarViewModel
    {
        public List<CartaoViewModel> Musicas { get; set; } = new();
        public List<CartaoViewModel> Playlists { get; set; } = new();
        public List<CartaoViewModel> Albuns { get; set; } = new();
        public List<CartaoViewModel> Artistas { get; set; } = new();
    }

    // Dados do carrossel
    public class CarrosselViewModel
    {
        public string Titulo { get; set; } = "";
        public string Formato { get; set; } = "album";

        public string? Controller { get; set; }
        public string? Action { get; set; }

        public List<CartaoViewModel> Cartoes { get; set; } = new();
    }
}
