using System;
using System.Collections.Generic;

namespace MusicHub_2DT.Models;

public partial class Plano
{
    public int IdPlano { get; set; }

    public string Nome { get; set; } = null!;

    public virtual ICollection<Usuario> Usuario { get; set; } = new List<Usuario>();
}
