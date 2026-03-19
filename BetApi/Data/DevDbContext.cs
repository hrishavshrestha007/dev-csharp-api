using System;
using BetApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BetApi.Data
{
    public class DevDbContext : DbContext
    {
        public DbSet<Project> Projects { get; set; }
        public DbSet<Developer> Developers { get; set; }
        public DbSet<Role> Roles  { get; set; }
        public DbSet<Team> Teams   { get; set; }
        public DbSet<ProjectType> ProjectTypes   { get; set; }
        
        public DbSet<User> Users { get; set; }

        public DevDbContext(DbContextOptions<DevDbContext> options) : base(options)
        {
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seeding ProjectTypes
            modelBuilder.Entity<ProjectType>().HasData(
                new ProjectType { Id = 1, Name = "Web Application" },
                new ProjectType { Id = 2, Name = "API" },
                new ProjectType { Id = 3, Name = "Mobile Application" }
            );

            // Seeding  Teams
            modelBuilder.Entity<Team>().HasData(
                new Team { Id = 1, Name = "Backend Team" },
                new Team { Id = 2, Name = "Frontend Team" },
                new Team { Id = 3, Name = "Mobile Team" }
            );

            // Seeding Projects
            modelBuilder.Entity<Project>().HasData(
                new Project { Id = 1, Name = "Ecommerce Website", ProjectTypeId = 1, TeamId = 1 },
                new Project { Id = 2, Name = "Banking API", ProjectTypeId = 2, TeamId = 1 },
                new Project { Id = 3, Name = "Fitness App", ProjectTypeId = 3, TeamId = 3 },
                new Project { Id = 4, Name = "Company Portal", ProjectTypeId = 1, TeamId = 2 },
                new Project { Id = 5, Name = "Inventory System", ProjectTypeId = 2, TeamId = 1 }
            );

            // Seeding Role
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Backend Developer" },
                new Role { Id = 2, Name = "Frontend Developer" },
                new Role { Id = 3, Name = "Tester" }
            );

            //Seeding Developer
            modelBuilder.Entity<Developer>().HasData(
                new Developer { Id = 1, Firstname = "John", Lastname = "Doe", RoleId = 1, TeamId = 1 },
                new Developer { Id = 2, Firstname = "Sarah", Lastname = "Smith", RoleId = 2, TeamId = 2 },
                new Developer { Id = 3, Firstname = "Mike", Lastname = "Johnson", RoleId = 1, TeamId = 1 }
            );
        }
    }
}
