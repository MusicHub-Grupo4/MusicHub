using Microsoft.AspNetCore.Mvc;

public class PerfilController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        // Dados de exemplo baseados na tela (troque pelos dados do banco)
        var model = new PerfilViewModel
        {
            Nome = "Joyce N.",
            NomeUsuario = "joycesilva",
            Status = "Me sentindo muito diva hoje.",
            Sentimento = "Feliz",
            Bio = "Sou apenas uma garota que ama livros de romance, ouvir música e sair com os amigos.",
            CaminhoCapa = "~/imgs/capa-padrao.jpg",
            CaminhoFoto = "~/img/foto-padrao.png",
            MusicaTitulo = "I Love You",
            MusicaArtista = "Billie Eilish",
            MusicaCapa = "~/img/capa-musica.jpg",
            LinkX = "https://x.com",
            LinkTikTok = "https://tiktok.com",
            LinkPinterest = "https://pinterest.com",
            LinkInstagram = "https://instagram.com",
            Playlists = new List<ItemPerfil>
            {
                new() { Nome = "Playlist 1", CaminhoImagem = "~/img/foto-padrao.png" },
                new() { Nome = "Playlist 2", CaminhoImagem = "~/img/foto-padrao.png" },
                new() { Nome = "Playlist 3", CaminhoImagem = "~/img/foto-padrao.png" },
                new() { Nome = "Playlist 4", CaminhoImagem = "~/img/foto-padrao.png" }
            },
            Artistas = new List<ItemPerfil>
            {
                new() { Nome = "Artista 1", CaminhoImagem = "~/img/foto-padrao.png" },
                new() { Nome = "Artista 2", CaminhoImagem = "~/img/foto-padrao.png" },
                new() { Nome = "Artista 3", CaminhoImagem = "~/img/foto-padrao.png" },
                new() { Nome = "Artista 4", CaminhoImagem = "~/img/foto-padrao.png" }
            },
            Albuns = new List<ItemPerfil>
            {
                new() { Nome = "Álbum 1", CaminhoImagem = "~/img/foto-padrao.png" },
                new() { Nome = "Álbum 2", CaminhoImagem = "~/img/foto-padrao.png" },
                new() { Nome = "Álbum 3", CaminhoImagem = "~/img/foto-padrao.png" },
                new() { Nome = "Álbum 4", CaminhoImagem = "~/img/foto-padrao.png" }
            }
        };

        return View(model);
    }

    // ... mantenha aqui suas actions Configuracao (GET e POST)
}