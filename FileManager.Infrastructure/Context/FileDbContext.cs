using FileManager.Domain;
using FileManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FileManager.Infrastructure.Context;

public sealed class FileDbContext(DbContextOptions<FileDbContext> options) : DbContext(options)
{
    public DbSet<FileRecord> Files => Set<FileRecord>();
    public DbSet<Job> Jobs => Set<Job>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var files = model.Entity<FileRecord>();
        files.ToTable("Files", "dbo");
        files.HasKey(x => x.Id);
        files.Property(x => x.Id).ValueGeneratedNever();
        files.Property(x => x.OriginalName).HasMaxLength(255).IsRequired();
        files.Property(x => x.StorageKey).HasMaxLength(500).IsRequired();
        files.HasIndex(x => x.StorageKey).IsUnique().HasDatabaseName("UQ_Files_StorageKey");
        files.Property(x => x.ContentType).HasMaxLength(150);
        files.Property(x => x.Sha256).HasMaxLength(64);
        files.Property(x => x.CreatedAt).HasColumnType("datetime2");

        var jobs = model.Entity<Job>();
        jobs.ToTable("Jobs", "dbo");
        jobs.HasKey(x => x.Id);
        jobs.Property(x => x.Id).ValueGeneratedNever();
        jobs.Property(x => x.JobType).HasMaxLength(100).IsRequired();
        jobs.Property(x => x.CreatedAt).HasColumnType("datetime2");
        jobs.Property(x => x.CompletedAt).HasColumnType("datetime2");
        jobs.Property(x => x.LeaseUntil).HasColumnType("datetime2");
        jobs.HasOne<FileRecord>().WithMany().HasForeignKey(x => x.FileId).OnDelete(DeleteBehavior.Restrict);
        jobs.HasIndex(x => new { x.Status, x.CreatedAt }).HasDatabaseName("IX_Jobs_Status_CreatedAt");
    }
}