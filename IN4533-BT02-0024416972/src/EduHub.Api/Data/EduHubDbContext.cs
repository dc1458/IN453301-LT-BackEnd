
using EduHub.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Api.Data;

public class EduHubDbContext : DbContext
{
    public EduHubDbContext(DbContextOptions<EduHubDbContext> options) : base(options)
    {}

    public DbSet<Member> Members => Set<Member>();

    public DbSet<Course> Courses => Set<Course>();

    public DbSet<Registration> Registrations
        => Set<Registration>();

    protected override void OnModelCreating (ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Members
        modelBuilder.Entity<Member>(entity =>
        {
            entity.ToTable("members");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .UseIdentityAlwaysColumn();

            entity.Property(x => x.FullName)
                .HasColumnName("full_name")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Email)
                .HasColumnName("email")
                .HasMaxLength(150)
                .IsRequired();

            entity.HasIndex(x => x.Email)
                .IsUnique();
        });

        // Courses
        modelBuilder.Entity<Course>(entity =>
    {
        entity.ToTable("courses");

        entity.HasKey(x => x.Id);

        entity.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        entity.Property(x => x.CourseName)
            .HasColumnName("course_name")
            .HasMaxLength(150)
            .IsRequired();

        entity.Property(x => x.Capacity)
            .HasColumnName("capacity")
            .IsRequired();

        entity.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
    });

        // Registrations
        modelBuilder.Entity<Registration>(entity =>
        {
            entity.ToTable("registrations", table =>
            {
                table.HasCheckConstraint(
                    "chk_registration_status",
                    "status IN ('pending', 'confirmed', 'cancelled')"
                );
            });

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .UseIdentityAlwaysColumn();

            entity.Property(x => x.MemberId)
                .HasColumnName("member_id");

            entity.Property(x => x.CourseId)
                .HasColumnName("course_id");

            entity.Property(x => x.Status)
                .HasColumnName("status")
                .HasMaxLength(20)
                .HasDefaultValue("pending");

            entity.Property(x => x.RegisteredAt)
                .HasColumnName("registered_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            // UNIQUE (member_id, course_id)
            entity.HasIndex(x => new
                {
                    x.MemberId,
                    x.CourseId
                })
                .IsUnique()
                .HasDatabaseName("uq_member_course");

            // Foreign Key: Member
            entity.HasOne(x => x.Member)
                .WithMany()
                .HasForeignKey(x => x.MemberId);

            // Foreign Key: Course
            entity.HasOne(x => x.Course)
                .WithMany()
                .HasForeignKey(x => x.CourseId);
        });
    }
}
