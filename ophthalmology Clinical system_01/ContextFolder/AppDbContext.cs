using Microsoft.EntityFrameworkCore;
using ophthalmology_Clinical_system_01.Entities;
using ophthalmology_Clinical_system_01.Models;

namespace ophthalmology_Clinical_system_01.ContextFolder;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AssistantSalary> AssistantSalaries { get; set; }

    public virtual DbSet<Doctor> Doctors { get; set; }

    public virtual DbSet<Examination> Examinations { get; set; }

    public virtual DbSet<EyeExam> EyeExams { get; set; }

    public virtual DbSet<Patient> Patients { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Connection string is now handled through dependency injection
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AssistantSalary>(entity =>
        {
            entity.HasKey(e => e.SalaryId).HasName("PK__Assistan__4BE204B7E348672A");

            entity.ToTable("AssistantSalary");

            entity.Property(e => e.SalaryId).HasColumnName("SalaryID");
            entity.Property(e => e.AssistantPercentage).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.AssistantShare)
                .HasComputedColumnSql("(([TotalFee]*[AssistantPercentage])/(100))", false)
                .HasColumnType("decimal(20, 8)");
            entity.Property(e => e.ExamId).HasColumnName("ExamID");
            entity.Property(e => e.TotalFee).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Exam).WithMany(p => p.AssistantSalaries)
                .HasForeignKey(d => d.ExamId)
                .HasConstraintName("FK__Assistant__ExamI__4AB81AF0");
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasKey(e => e.DoctorId).HasName("PK__Doctor__2DC00EDF54A88EA2");

            entity.ToTable("Doctor");

            entity.Property(e => e.DoctorId).HasColumnName("DoctorID");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.PriceOfExam).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PriceOfReExam).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<Examination>(entity =>
        {
            entity.HasKey(e => e.ExamId).HasName("PK__Examinat__297521A737CD3BB7");

            entity.ToTable("Examination");

            entity.Property(e => e.ExamId).HasColumnName("ExamID");
            entity.Property(e => e.Complain).HasColumnType("text");
            entity.Property(e => e.Decision).HasColumnType("text");
            entity.Property(e => e.DoctorId).HasColumnName("DoctorID");
            entity.Property(e => e.ExamDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.History).HasColumnType("text");
            entity.Property(e => e.PatientId).HasColumnName("PatientID");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Examinations)
                .HasForeignKey(d => d.DoctorId)
                .HasConstraintName("FK__Examinati__Docto__3D5E1FD2");

            entity.HasOne(d => d.Patient).WithMany(p => p.Examinations)
                .HasForeignKey(d => d.PatientId)
                .HasConstraintName("FK__Examinati__Patie__3C69FB99");
        });

        modelBuilder.Entity<EyeExam>(entity =>
        {
            entity.HasKey(e => e.EyeExamId).HasName("PK__EyeExam__C99F26AD4E0B05C8");

            entity.ToTable("EyeExam");

            entity.Property(e => e.EyeExamId).HasColumnName("EyeExamID");
            entity.Property(e => e.Adnexa)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Bcva)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("BCVA");
            entity.Property(e => e.Cat)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Cornea)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Cycloread1)
                .HasColumnType("decimal(6, 3)")
                .HasColumnName("CYCLORead1");
            entity.Property(e => e.Cycloread2)
                .HasColumnType("decimal(6, 3)")
                .HasColumnName("CYCLORead2");
            entity.Property(e => e.Cycloread3)
                .HasColumnType("decimal(6, 3)")
                .HasColumnName("CYCLORead3");
            entity.Property(e => e.ExamId).HasColumnName("ExamID");
            entity.Property(e => e.EyeSide)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Fundus).HasColumnType("text");
            entity.Property(e => e.Gread1)
                .HasColumnType("decimal(6, 3)")
                .HasColumnName("GRead1");
            entity.Property(e => e.Gread2)
                .HasColumnType("decimal(6, 3)")
                .HasColumnName("GRead2");
            entity.Property(e => e.Gread3)
                .HasColumnType("decimal(6, 3)")
                .HasColumnName("GRead3");
            entity.Property(e => e.Iop)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("IOP");
            entity.Property(e => e.Ivi)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IVI");
            entity.Property(e => e.Lens)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PostSegmentRemarks).HasColumnType("text");
            entity.Property(e => e.Prp)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PRP");
            entity.Property(e => e.R1).HasColumnType("decimal(6, 3)");
            entity.Property(e => e.R2).HasColumnType("decimal(6, 3)");
            entity.Property(e => e.R3).HasColumnType("decimal(6, 3)");
            entity.Property(e => e.Squint).HasColumnType("text");
            entity.Property(e => e.Va)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("VA");
            entity.Property(e => e.Yag)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.Exam).WithMany(p => p.EyeExams)
                .HasForeignKey(d => d.ExamId)
                .HasConstraintName("FK__EyeExam__ExamID__47DBAE45");
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(e => e.PatientId).HasName("PK__Patient__970EC346CB567C17");

            entity.ToTable("Patient");

            entity.Property(e => e.PatientId).HasColumnName("PatientID");
            entity.Property(e => e.ContactInfo).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCACC8C6AF4B");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E4C75B706B").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.Role).HasMaxLength(50);
            entity.Property(e => e.Username).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
