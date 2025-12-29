using Microsoft.EntityFrameworkCore;// to use Entity Framework Core features
// using studentwithDB.Models;

public class AppDbContext : DbContext //DB to interact with database 
{
    public DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)//DbContextOptionsBuilder class to modify settings of DbContext
    {
        options.UseSqlServer(
            "Server=.;Database=EfCoreBasicsDB;Trusted_Connection=True;TrustServerCertificate=True"
        );//connection string to connect to SQL Server database
    }
}