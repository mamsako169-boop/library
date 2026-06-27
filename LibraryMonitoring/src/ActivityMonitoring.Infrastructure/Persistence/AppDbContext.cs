using ActivityMonitoring.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ActivityMonitoring.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<LoanEvent> LoanEvents => Set<LoanEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(b =>
        {
            b.HasKey(r => r.Id);
            b.Property(r => r.Name).IsRequired().HasMaxLength(50);
            b.HasIndex(r => r.Name).IsUnique();
        });

        modelBuilder.Entity<User>(b =>
        {
            b.HasKey(u => u.Id);
            b.Property(u => u.UserName).IsRequired().HasMaxLength(100);
            b.HasIndex(u => u.UserName).IsUnique();
            b.Property(u => u.PasswordHash).IsRequired();
            b.HasOne(u => u.Role)
             .WithMany(r => r.Users)
             .HasForeignKey(u => u.RoleId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LoanEvent>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.BookTitle).IsRequired().HasMaxLength(200);
            b.Property(e => e.Source).HasMaxLength(50);
            b.HasIndex(e => e.BookTitle);          // индекс под фильтр по книге
            b.HasIndex(e => e.EventType);
            b.HasIndex(e => e.CreatedAt);
            b.HasOne(e => e.User)
             .WithMany(u => u.Events)
             .HasForeignKey(e => e.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
