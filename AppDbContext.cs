using Microsoft.Azure.Cosmos.Core.Collections;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace pract12_TRPO
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<UserProfile> UserProfile { get; set; }
        public DbSet<Role> Roles { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder
        optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-SHKSOAD\\SQLEXPRESS;Database=Pract12;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>() // отношение один-к-одному
            .HasOne(s => s.UserProfile)
            .WithOne(ps => ps.Student)
            .HasForeignKey<UserProfile>(ps => ps.StudentId);

            modelBuilder.Entity<Role>() // отношение один-ко-многим
            .HasMany(g => g.Students)
            .WithOne(s => s.Role)
            .HasForeignKey(s => s.RoleId);
        }
    }
}
