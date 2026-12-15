namespace MusicHub_2DT.ViewModel;

public class UsuarioListaViewModel
{
    public int IdUsuario { get; set; }
    public string Nome { get; set; } = "";
    public string Email { get; set; } = "";
    public byte NivelAcesso { get; set; }
    public int? IdPlano { get; set; }
    public string? FotoUrl { get; set; }
    public bool? Ativo { get; set; }
}