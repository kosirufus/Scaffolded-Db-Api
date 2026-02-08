using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace ScaffoldedDbApi.Models;

public partial class UserDbContext : DbContext
{
    public UserDbContext()
    {
    }

    public UserDbContext(DbContextOptions<UserDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<User> Users { get; set; }
    

    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
      //  => optionsBuilder.UseMySql("name=DefaultConnection", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.44-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Username).HasName("PRIMARY");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "EMAIL_UNIQUE").IsUnique();

            entity.HasIndex(e => e.Username, "USERNAME_UNIQUE").IsUnique();

            entity.Property(e => e.Username)
                .HasMaxLength(45)
                .HasColumnName("USERNAME");
            entity.Property(e => e.AccessFailedCount).HasDefaultValueSql("'0'");
            entity.Property(e => e.ConcurrencyStamp).HasMaxLength(250);
            entity.Property(e => e.Email)
                .HasMaxLength(45)
                .HasColumnName("EMAIL");
            entity.Property(e => e.EmailConfirmed).HasDefaultValueSql("'0'");
            entity.Property(e => e.Firstname)
                .HasMaxLength(45)
                .HasColumnName("FIRSTNAME");
            entity.Property(e => e.Id)
                .HasMaxLength(255)
                .HasColumnName("ID");
            entity.Property(e => e.Lastname)
                .HasMaxLength(45)
                .HasColumnName("LASTNAME");
            entity.Property(e => e.LockoutEnabled).HasDefaultValueSql("'1'");
            entity.Property(e => e.LockoutEnd).HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(45)
                .HasColumnName("NAME");
            entity.Property(e => e.NormalizedEmail).HasMaxLength(50);
            entity.Property(e => e.NormalizedUserName).HasMaxLength(50);
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .HasColumnName("PASSWORD");
            entity.Property(e => e.PasswordHash).HasColumnType("text");
            entity.Property(e => e.PhoneNumber).HasMaxLength(50);
            entity.Property(e => e.PhoneNumberConfirmed).HasDefaultValueSql("'0'");
            entity.Property(e => e.Role)
                .HasMaxLength(45)
                .HasColumnName("ROLE");
            entity.Property(e => e.SecurityStamp).HasMaxLength(250);
            entity.Property(e => e.TwoFactorEnabled).HasDefaultValueSql("'0'");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
