using System;
using System.Collections.Generic;

namespace MusicHub_2DT.Models;

public partial class PlaylistMusica
{
    public int IdPlaylistMusica { get; set; }

    public int IdPlaylist { get; set; }

    public int IdMusica { get; set; }

    public DateTime DataAdicao { get; set; }

    public int Ordem { get; set; }

    public virtual Musica IdMusicaNavigation { get; set; } = null!;

    public virtual Playlist IdPlaylistNavigation { get; set; } = null!;
}
