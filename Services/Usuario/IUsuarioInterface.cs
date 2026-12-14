using ApiUsuario.Dto.Usuario;
using ApiUsuario.Dto.Usuario.Login;
using ApiUsuario.Models;

namespace ApiUsuario.Services.Usuario
{
    public interface IUsuarioInterface
    {
        //taks porque e um sistema Assicrono.
        Task<ResponseModel<UsuarioModel>> RegistrarUsuario(UsuarioCriacaoDto usuario);

        Task<ResponseModel<List<UsuarioModel>>> ListarUsuarios();

        Task<ResponseModel<UsuarioModel>> BuscarUsuarioPorId(int Id);
        Task<ResponseModel<UsuarioModel>> AtualizarUsuario(UsuarioEdicaoDto usuario);

        Task<ResponseModel<UsuarioModel>> RemoverUsuario(int Id);

        Task<ResponseModel<UsuarioModel>> Login(UsuarioLoginDto usuarioLoginDto);

    }
}
