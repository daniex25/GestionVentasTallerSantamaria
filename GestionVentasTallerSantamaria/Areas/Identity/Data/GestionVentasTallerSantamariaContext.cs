using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestionVentasTallerSantamaria.Data;

public class GestionVentasTallerSantamariaContext : IdentityDbContext<IdentityUser>
{
    public GestionVentasTallerSantamariaContext(DbContextOptions<GestionVentasTallerSantamariaContext> options)
        : base(options)
    {
    }
    
    public GestionVentasTallerSantamariaContext()
    {

    }

    public DbSet<GestionVentasTallerSantamaria.Models.Entidad.ProductoSantamaria> ProductoSantamaria { get; set; }
    public DbSet<GestionVentasTallerSantamaria.Models.Entidad.VehiculoSantamaria> VehiculoSantamaria { get; set; }

    public DbSet<GestionVentasTallerSantamaria.Models.Entidad.VentaSantamaria> VentaSantamaria { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=DESKTOP-6C53PKU;Database=DBTallerSA;" +
            "Password=1234;User Id=sa;MultipleActiveResultSets=True;Encrypt=False");
    }
}
