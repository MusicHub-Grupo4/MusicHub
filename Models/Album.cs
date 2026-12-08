using System;
using System.Collections.Generic;

namespace MusicHub_2DT.Models;

public partial class Album
{
    public int IdAlbum { get; set; }

    public int IdUsuario { get; set; }

    public string Nome { get; set; } = null!;

    public string? Descricao { get; set; }

    public string? CapaUrl { get; set; }

    public DateOnly? DataLancamento { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<Musica> Musica { get; set; } = new List<Musica>();
}
