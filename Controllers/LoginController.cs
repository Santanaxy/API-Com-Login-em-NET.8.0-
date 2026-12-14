
using ApiUsuario.Dto.Usuario;
using ApiUsuario.Dto.Usuario.Login;
using ApiUsuario.Models;
using ApiUsuario.Services.Usuario;
using Microsoft.AspNetCore.Mvc;

namespace ApiUsuario.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class LoginController : ControllerBase
    {
        private readonly IUsuarioInterface _usuarioInterface;
        public LoginController(IUsuarioInterface usuarioInterface)
        {
            _usuarioInterface = usuarioInterface;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(UsuarioLoginDto usuarioLoginDto)
        {
            var usuario = await _usuarioInterface.Login(usuarioLoginDto);
            return Ok(usuario);
        }


        [HttpPost("Register")]
        public async Task<IActionResult> RegistrarUsuario(UsuarioCriacaoDto usuarioCriacoDto)
        {
            var usuario = await _usuarioInterface.RegistrarUsuario(usuarioCriacoDto);
            return Ok(usuario);
        }



    }
}
