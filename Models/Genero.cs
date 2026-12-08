using System;
using System.Collections.Generic;

namespace MusicHub_2DT.Models;

public partial class Genero
{
    public int IdGenero { get; set; }

    public string Nome { get; set; } = null!;

    public virtual ICollection<Musica> Musica { get; set; } = new List<Musica>();
}
