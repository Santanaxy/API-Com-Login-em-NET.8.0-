using ApiUsuario.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace ApiUsuario.Data
{
    public class AppDbContext : DbContext
    {
        //Construtor do DbContext que recebe as informações de para conexão com o banco de dados
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {


        }

        public DbSet<UsuarioModel> tbl_Usuario { get; set; }

    }
}
