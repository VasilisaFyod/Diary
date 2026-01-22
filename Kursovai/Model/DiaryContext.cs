 using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
namespace Kursovai.Model;

public partial class DiaryContext : DbContext
{
    public DiaryContext()
    {
    }

    public DiaryContext(DbContextOptions<DiaryContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Emotion> Emotions { get; set; }

    public virtual DbSet<Entry> Entries { get; set; }

    public virtual DbSet<Medium> Media { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var configuration = new ConfigurationBuilder()
        .SetBasePath(@"C:\Users\Asus\source\repos\Kursovai\Kursovai") 
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .Build();

        var connectionString = configuration.GetConnectionString("DB");
        optionsBuilder.UseSqlServer(connectionString);
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Emotion>(entity =>
        {
            entity.HasKey(e => e.EmotionId).HasName("PK__Emotion__25B02E11E3D04767");

            entity.ToTable("Emotion");

            entity.Property(e => e.EmotionId).HasColumnName("EmotionID");
            entity.Property(e => e.Name)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Entry>(entity =>
        {
            entity.HasKey(e => e.EntryId).HasName("PK__Entry__F57BD2D7A8347A3A");

            entity.ToTable("Entry");

            entity.Property(e => e.EntryId).HasColumnName("EntryID");
            entity.Property(e => e.Content)
                .IsUnicode(false)
                .HasColumnName("content");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.EmotionId).HasColumnName("EmotionID");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updatedAt");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Emotion).WithMany(p => p.Entries)
                .HasForeignKey(d => d.EmotionId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__Entry__EmotionID__2F10007B");

            entity.HasOne(d => d.User).WithMany(p => p.Entries)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Entry__UserID__300424B4");
        });

        modelBuilder.Entity<Medium>(entity =>
        {
            entity.HasKey(e => e.MediaId).HasName("PK__Media__B2C2B5AFE2EB364D");

            entity.Property(e => e.MediaId).HasColumnName("MediaID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.EntryId).HasColumnName("EntryID");
            entity.Property(e => e.Type)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("type");
            entity.Property(e => e.Url)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("url");

            entity.HasOne(d => d.Entry).WithMany(p => p.Media)
                .HasForeignKey(d => d.EntryId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Media__EntryID__34C8D9D1");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__User__1788CCAC564EA194");

            entity.ToTable("User");

            entity.HasIndex(e => e.Login, "UQ__User__7838F2726A5B2BBE").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.LastLogin)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("lastLogin");
            entity.Property(e => e.Login)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("login");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("password");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
