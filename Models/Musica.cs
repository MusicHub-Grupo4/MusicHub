using System;
using System.Collections.Generic;

namespace MusicHub_2DT.Models;

public partial class Musica
{
    public int IdMusica { get; set; }

    public int IdUsuario { get; set; }

    public int IdGenero { get; set; }

    public int? IdAlbum { get; set; }

    public string Titulo { get; set; } = null!;

    public int DuracaoSegundos { get; set; }

    public int? NumeroFaixa { get; set; }

    public string ArquivoAudioUrl { get; set; } = null!;

    public string? CapaUrl { get; set; }

    public DateTime DataPublicacao { get; set; }

    public virtual Album? Album { get; set; }

    public virtual Genero IdGeneroNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<PlaylistMusica> PlaylistMusica { get; set; } = new List<PlaylistMusica>();
}
