using luiz.magnagnagno.models;
using Microsoft.EntityFrameworkCore;

namespace luiz.magnagnagno.data;

public class AppDbContext : DbContext
{

    public DbSet<Livro> Livros { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=matheusMuller_luizMagnagnagno.db");
    }
}