using Microsoft.EntityFrameworkCore;
using ProjectManagementApi.Models;

namespace ProjectManagementApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<Worker> Workers { get; set; }
    public DbSet<Manager> Managers { get; set; }
    public DbSet<Consultant> Consultants { get; set; }
    public DbSet<ScenarioType> ScenarioTypes { get; set; }
<<<<<<< HEAD
=======
    public DbSet<HrmStatsDto> Hrm { get; set; }
>>>>>>> a22e910 (Initial clean commit)

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Worker>()
            .UseTptMappingStrategy(); // Table Per Type inheritance
    }
}
