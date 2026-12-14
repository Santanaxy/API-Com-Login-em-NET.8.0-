using ApiUsuario.Models;
using Microsoft.EntityFrameworkCore.Storage.Json;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;

namespace ApiUsuario.Services.Senha
{
    public class SenhaService : ISenhaInterface
    {
        private readonly IConfiguration _config;

        public SenhaService(IConfiguration config)
        {
            _config = config;
        }




        public void CriarSenhaHash(string senha, out byte[] senhaHash, out byte[] senhaSalt)
        {
            using (var hmac = new HMACSHA512())
            {
                senhaSalt = hmac.Key; // Gera uma chave
                senhaHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(senha));
                // gera um chave usando o algoritmo HMACSHA512 e a senha do usuário, convertendo a senha para bytes usando UTF8
            }
        }

        public bool VerificarSenhaHash(string senha, byte[] senhaHash, byte[] senhaSalt)
        {
            using (var hmac = new HMACSHA512(senhaSalt)) 
            { 
                var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(senha));
                return  computedHash.SequenceEqual(senhaHash); // compara o hash gerado com o hash armazenado no banco de dados

            }
        }

        public string CriarToken(UsuarioModel usuarioModel)
        {
            List<Claim> claims = new List<Claim> 
            {
                new Claim("Email",usuarioModel.Email),
                new Claim("Usuario",usuarioModel.Usuario)
            };

            var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_config.GetSection("AppSettings:Token").Value));


            var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);


            var token = new JwtSecurityToken
                (
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: cred
                );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);
                
            return jwt;
        }
    }
}
