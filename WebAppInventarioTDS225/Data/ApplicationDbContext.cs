using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WebAppInventarioTDS225.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public class Usuario : IdentityUser
        {
            public string Nombres { get; set; }
            public string Apellidos { get; set; }
            public string Dni { get; set; }
            public string Sexo { get; set; }
            public string Direccion { get; set; }
        }
        public ApplicationDbContext()
        {
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<WebAppInventarioTDS225.Models.Entidades.Producto> Producto { get; set; }
        public DbSet<WebAppInventarioTDS225.Models.Entidades.Categoria> Categoria { get; set; }
        public DbSet<WebAppInventarioTDS225.Models.Entidades.UnidadMedida> UnidadMedida { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-6C53PKU;Database=DBInventarioTDS225v6;" +
                "Password=1234;User Id=sa;MultipleActiveResultSets=True;Encrypt=False");
        }
    }
}
