using System;
using System.Collections.Generic;

namespace MusicHub_2DT.Models;

public partial class Playlist
{
    public int IdPlaylist { get; set; }

    public int IdUsuario { get; set; }

    public string Nome { get; set; } = null!;

    public string? Descricao { get; set; }

    public string? CapaUrl { get; set; }

    public DateTime DataCriacao { get; set; }

    public bool Publica { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<PlaylistMusica> PlaylistMusica { get; set; } = new List<PlaylistMusica>();
}
