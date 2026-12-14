using ApiUsuario.Data;
using ApiUsuario.Dto.Usuario;
using ApiUsuario.Dto.Usuario.Login;
using ApiUsuario.Models;
using ApiUsuario.Services.Senha;
using Microsoft.EntityFrameworkCore;

namespace ApiUsuario.Services.Usuario;

public class UsuarioService : IUsuarioInterface
{
    private readonly AppDbContext _context;
    private readonly ISenhaInterface _senhaInterface;

    public UsuarioService(AppDbContext context, ISenhaInterface senhaInterface)
    {
        _context = context;
        _senhaInterface = senhaInterface;
    }

    public async Task<ResponseModel<UsuarioModel>> Login(UsuarioLoginDto usuarioLoginDto)
    {
        ResponseModel<UsuarioModel> response = new ResponseModel<UsuarioModel>();


        try
        {

            var usuario = await _context.tbl_Usuario.FirstOrDefaultAsync(UserBanco => UserBanco.Email == usuarioLoginDto.Email);

            if (usuario == null)
            {
                response.Dados = usuario;
                response.Status = false;
                response.Mensagem = "Usuario não Localizado";
                return response;
            }

            if (!_senhaInterface.VerificarSenhaHash(usuarioLoginDto.Senha, usuario.SenhaHash, usuario.SenhaSalt))
            {
                response.Mensagem = "Credenciais Inválidas";
                response.Status = false;
                return response;
            }

            var token = _senhaInterface.CriarToken(usuario);

            usuario.Token = token;

            _context.Update(usuario);
            await _context.SaveChangesAsync();

            response.Dados = usuario;
            response.Mensagem = "Login realizado com sucesso";

            return response;



        }
        catch (Exception ex)
        {


            response.Mensagem = ex.Message;
            response.Status = false;
            return response;

        }
    }



    public async Task<ResponseModel<UsuarioModel>> AtualizarUsuario(UsuarioEdicaoDto usuario)
    {
        ResponseModel<UsuarioModel> response = new ResponseModel<UsuarioModel>();
        try
        {
            var usuarioExistente = await _context.tbl_Usuario.FindAsync(usuario.ID);
            if (usuarioExistente == null)
            {
                response.Mensagem = "Usuario não Localizado";
                response.Status = false;
                return response;
            }
            usuarioExistente.Usuario = usuario.Usuario;
            usuarioExistente.Nome = usuario.Nome;
            usuarioExistente.Sobrenome = usuario.Sobrenome;
            usuarioExistente.Email = usuario.Email;
            usuarioExistente.DataAlteracao = DateTime.Now;

            _context.Update(usuarioExistente);
            _context.SaveChangesAsync();
            response.Dados = usuarioExistente;
            response.Mensagem = "Usuario Atualizado com Sucesso";
            response.Status = true;
            return response;
        }
        catch (Exception ex)
        {
            response.Mensagem = ex.Message;
            response.Status = false;
            return response;
        }
    }

    public async Task<ResponseModel<UsuarioModel>> BuscarUsuarioPorId(int Id)
    {
        ResponseModel<UsuarioModel> response = new ResponseModel<UsuarioModel>();

        try
        {
            var usuario = await _context.tbl_Usuario.FindAsync(Id);

            if (usuario == null)
            {

                response.Mensagem = "Usuario não Localizado";
                response.Status = false;
                return response;
            }


            response.Dados = usuario;
            response.Mensagem = "Usuario Localizado com Sucesso";
            return response;

        }
        catch (Exception ex)
        {
            response.Mensagem = ex.Message;
            response.Status = false;
            return response;

        }

    }


    //Implementação da função ListarUsuarios que retorna uma lista de usuários do banco de dados.
    public async Task<ResponseModel<List<UsuarioModel>>> ListarUsuarios()
    {
        ResponseModel<List<UsuarioModel>> response = new ResponseModel<List<UsuarioModel>>();

        try
        {
            var usuarios = await _context.tbl_Usuario.ToListAsync();
            response.Mensagem = "Usuarios Localizados";
            response.Dados = usuarios;
            response.Status = true;
        }
        catch (Exception ex)
        {
            response.Mensagem = ex.Message;
            response.Status = false;
            return response;
        }

        return response;
    }





    //implementação da função RegistrarUsuario que recebe um objeto UsuarioCriacaoDto e registra um novo usuário no banco de dados.
    public async Task<ResponseModel<UsuarioModel>> RegistrarUsuario(UsuarioCriacaoDto usuarioCriacaoDto)
    {
        ResponseModel<UsuarioModel> response = new ResponseModel<UsuarioModel>();

        try
        {
            if (!VerificaSeExisteEmailUsuarioRepetidos(usuarioCriacaoDto))
            {
                response.Mensagem = "Email/Usuario Ja Cadastrado";
                response.Status = false;
                return response;
            }

            _senhaInterface.CriarSenhaHash(usuarioCriacaoDto.Senha, out byte[] senhaHash, out byte[] senhaSalt);


            UsuarioModel usuarioModel = new UsuarioModel()
            {
                Usuario = usuarioCriacaoDto.Usuario,
                Email = usuarioCriacaoDto.Email,
                Nome = usuarioCriacaoDto.Nome,
                Sobrenome = usuarioCriacaoDto.Sobrenome,
                DataCriacao = DateTime.Now,
                SenhaHash = senhaHash,
                SenhaSalt = senhaSalt

            };

            _context.Add(usuarioModel);
            await _context.SaveChangesAsync();

            response.Mensagem = "Usuario Cadastrado Com Sucesso";
            response.Status = true;
            response.Dados = usuarioModel;
            return response;

        }
        catch (Exception ex)
        {
            response.Mensagem = ex.Message;
            response.Status = false;
            return response;
        }
    }

    public async Task<ResponseModel<UsuarioModel>> RemoverUsuario(int Id)
    {
        ResponseModel<UsuarioModel> response = new ResponseModel<UsuarioModel>();
        try
        {
            var usuarioExistente = await _context.tbl_Usuario.FindAsync(Id);
            if (usuarioExistente == null)
            {
                response.Mensagem = "Usuario não Localizado";
                response.Status = false;
                return response;
            }

            _context.Remove(usuarioExistente);
            _context.SaveChanges();
            response.Dados = usuarioExistente;
            response.Mensagem = "Usuario Deletado com Sucesso";
            response.Status = true;
            return response;
        }
        catch (Exception ex)
        {
            response.Mensagem = ex.Message;
            response.Status = false;
            return response;
        }
    }

    public bool VerificaSeExisteEmailUsuarioRepetidos(UsuarioCriacaoDto usuarioCriacaoDto)
    {
        var usuario = _context.tbl_Usuario.FirstOrDefault(item => item.Email == usuarioCriacaoDto.Email || item.Usuario == usuarioCriacaoDto.Usuario);


        if (usuario != null)
        {
            return false;
        }

        return true;
    }

}

