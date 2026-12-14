using ApiUsuario.Dto.Usuario;
using ApiUsuario.Models;
using ApiUsuario.Services.Usuario;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiUsuario.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioInterface _usuarioInterface;


      
        public UsuarioController(IUsuarioInterface usuarioInterface)
        {
            _usuarioInterface = usuarioInterface;
        }

        [HttpGet]
        public async Task<ActionResult> LIstarUsuario()
        {
            var usuarios = await _usuarioInterface.ListarUsuarios();

            return Ok(usuarios);
        }

        [HttpGet("{Id}")]

        public async Task<IActionResult> BuscarUsuarioPorId(int Id)
        {

            var usuario = await _usuarioInterface.BuscarUsuarioPorId(Id);
            return Ok(usuario);

        }

        [HttpPut]

        public async Task<IActionResult> AtualizarUsuario(UsuarioEdicaoDto usuario)
        {
            var usuarioAtualizar = await _usuarioInterface.AtualizarUsuario(usuario);
            return Ok(usuario);
        }

        [HttpDelete("{Id}")]

        public async Task<IActionResult> RemoverUsuario(int Id)
        {
            var RemoverUsuario = await _usuarioInterface.RemoverUsuario(Id);
            return Ok(RemoverUsuario);
        }


    }
}
