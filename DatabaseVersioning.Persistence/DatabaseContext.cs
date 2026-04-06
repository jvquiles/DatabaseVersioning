using DatabaseVersioning.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace DatabaseVersioning.Persistence;

public class DatabaseContext(DbContextOptions<DatabaseContext> options)
        : DbContext(options)
{
    DbSet<Account> Accounts { get; set; }
    DbSet<AccountHolder> AccountHolders { get; set; }
    DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DatabaseContext).Assembly);
    }
}