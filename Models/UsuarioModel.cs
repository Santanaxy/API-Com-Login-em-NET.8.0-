namespace ApiUsuario.Models;

public class UsuarioModel
{
    public int ID { get; set; } 

    public string Usuario { get; set; } = string.Empty;

    public string Nome { get; set; } = string.Empty;

    public string Sobrenome { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Token { get; set; } = string.Empty;

    public DateTime DataCriacao { get; set; } = new DateTime();

    public DateTime DataAlteracao { get; set; } = new DateTime();   

    // Hash e a senha do usuário padrão com criptografia.
    public byte[] SenhaHash { get; set; } = new byte[0];
    //Salt e uma senha criptografada que vai modificando(token).
    public byte[] SenhaSalt { get; set; } = new byte[0];

}
