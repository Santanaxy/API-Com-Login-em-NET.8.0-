namespace ApiUsuario.Models;


//O <T> esta representando um dado generico pode ser qualquer coisa.
public class ResponseModel <T>
{
    public T? Dados { get; set; }

    public string Mensagem { get; set; } = string.Empty;

    public bool Status { get; set; } = true;

}

