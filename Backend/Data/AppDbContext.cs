using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, Name = "Arafat Hossain", Email = "arafat@example.com", Phone = "+8801711001100", Address = "Dhaka" },
            new Student { Id = 2, Name = "Nusrat Jahan", Email = "nusrat@example.com", Phone = "+8801711002200", Address = "Chittagong" },
            new Student { Id = 3, Name = "Tanvir Ahmed", Email = "tanvir@example.com", Phone = "+8801711003300", Address = "Khulna" }
        );
    }
}
