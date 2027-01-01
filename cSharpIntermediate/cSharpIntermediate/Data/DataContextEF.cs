using cSharpIntermediate.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace cSharpIntermediate.Data
{
  public class DataContextEF : DbContext
  {
    public DbSet<Computer> Computer {get; set;}
    private IConfiguration _config;

    public DataContextEF(IConfiguration config)
    {
      _config = config;
    }

    
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
      if (!options.IsConfigured)
      {
        options.UseSqlServer(_config.GetConnectionString("DefaultConnection"), options => options.EnableRetryOnFailure());
      }
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      modelBuilder.HasDefaultSchema("TutorialsAppScheema");

      modelBuilder.Entity<Computer>().
      //HasNoKey();
      HasKey(id =>id.ComputerId);

      //EF will be looking for the default schema which is the DBO, we dont have it so we have to tell it where to look
      // modelBuilder.Entity<Computer>().ToTable("Computer", "TutorialsAppScheema");
       // modelBuilder.Entity<Computer>().ToTable("tablename", "schemaNAme");
    }
  }
}