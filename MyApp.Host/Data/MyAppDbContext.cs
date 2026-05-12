using Microsoft.EntityFrameworkCore;
using MyApp.Host.Data.Features.Auth;
using MyApp.Host.Data.Features.Biodatas;

namespace MyApp.Host.Data;

public class MyAppDbContext : DbContext
{
    public MyAppDbContext(DbContextOptions<MyAppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Biodata> Biodatas => Set<Biodata>();
    public DbSet<Education> Educations => Set<Education>();
    public DbSet<Training> Trainings => Set<Training>();
    public DbSet<WorkExperience> WorkExperiences => Set<WorkExperience>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(e => e.Password)
                .IsRequired();
        });

        modelBuilder.Entity<Biodata>(entity =>
        {
            entity.ToTable("Biodata");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.FullName)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(x => x.PositionApplied)
                .HasMaxLength(150);

            entity.Property(x => x.KtpNumber)
                .HasMaxLength(50);

            entity.Property(x => x.Gender)
                .HasMaxLength(20);

            entity.Property(x => x.Religion)
                .HasMaxLength(50);

            entity.Property(x => x.BloodType)
                .HasMaxLength(10);

            entity.Property(x => x.MaritalStatus)
                .HasMaxLength(50);

            entity.Property(x => x.KtpAddress)
                .HasMaxLength(500);

            entity.Property(x => x.CurrentAddress)
                .HasMaxLength(500);

            entity.Property(x => x.Email)
                .HasMaxLength(150);

            entity.Property(x => x.PhoneNumber)
                .HasMaxLength(30);

            entity.Property(x => x.EmergencyContact)
                .HasMaxLength(200);

            entity.Property(x => x.PlaceOfBirth)
                .HasMaxLength(150);

            entity.HasMany(x => x.Educations)
                .WithOne(x => x.Biodata)
                .HasForeignKey(x => x.BiodataId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(x => x.Trainings)
                .WithOne(x => x.Biodata)
                .HasForeignKey(x => x.BiodataId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(x => x.WorkExperiences)
                .WithOne(x => x.Biodata)
                .HasForeignKey(x => x.BiodataId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Education>(entity =>
        {
            entity.ToTable("Educations");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.SchoolName)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(x => x.Major)
                .HasMaxLength(150);
        });

        modelBuilder.Entity<Training>(entity =>
        {
            entity.ToTable("Trainings");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.TrainingName)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(x => x.Organizer)
                .HasMaxLength(150);
        });

        modelBuilder.Entity<WorkExperience>(entity =>
        {
            entity.ToTable("WorkExperiences");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.CompanyName)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(x => x.Position)
                .HasMaxLength(150);
        });

        base.OnModelCreating(modelBuilder);
    }
}