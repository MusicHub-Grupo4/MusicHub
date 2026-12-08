using System;
using System.Collections.Generic;

namespace MusicHub_2DT.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Senha { get; set; } = null!;

    public DateOnly DataNascimento { get; set; }

    public byte NivelAcesso { get; set; }

    public int IdPlano { get; set; }

    public string? Biografia { get; set; }

    public string? FotoUrl { get; set; }

    public bool Ativo { get; set; }

    public DateTime DataCadastro { get; set; }

    public virtual ICollection<Album> Album { get; set; } = new List<Album>();

    public virtual Plano IdPlanoNavigation { get; set; } = null!;

    public virtual ICollection<Musica> Musica { get; set; } = new List<Musica>();

    public virtual ICollection<Playlist> Playlist { get; set; } = new List<Playlist>();
}
