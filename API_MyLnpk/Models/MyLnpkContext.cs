using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace API_MyLnpk.Models;

public partial class MyLnpkContext : DbContext
{
    public MyLnpkContext()
    {
    }

    public MyLnpkContext(DbContextOptions<MyLnpkContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CriteriaDescription> CriteriaDescriptions { get; set; }

    public virtual DbSet<CriteriaTitle> CriteriaTitles { get; set; }

    public virtual DbSet<Criterion> Criteria { get; set; }

    public virtual DbSet<JenisPeranan> JenisPeranans { get; set; }

    public virtual DbSet<MarkahPenilaian> MarkahPenilaians { get; set; }

    public virtual DbSet<RefCriterion> RefCriteria { get; set; }

    public virtual DbSet<StatusPenilaian> StatusPenilaians { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=pdbsql1601;Initial Catalog=MyLnpk;User=sa; Password=s@2016; Trusted_Connection=False;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CriteriaDescription>(entity =>
        {
            entity.ToTable("Criteria_Description");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasColumnName("description");
            entity.Property(e => e.Status).HasColumnName("status");
        });

        modelBuilder.Entity<CriteriaTitle>(entity =>
        {
            entity.ToTable("Criteria_Title");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Title)
                .HasMaxLength(50)
                .HasColumnName("title");
        });

        modelBuilder.Entity<Criterion>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Instant)
                .HasMaxLength(5)
                .HasColumnName("instant");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasColumnName("title");
        });

        modelBuilder.Entity<JenisPeranan>(entity =>
        {
            entity.ToTable("Jenis_Peranan");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Kod)
                .HasMaxLength(10)
                .HasColumnName("kod");
            entity.Property(e => e.Nama)
                .HasMaxLength(100)
                .HasColumnName("nama");
            entity.Property(e => e.Status).HasColumnName("status");
        });

        modelBuilder.Entity<MarkahPenilaian>(entity =>
        {
            entity.ToTable("Markah_Penilaian");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.CriId).HasColumnName("cri_id");
            entity.Property(e => e.DescId).HasColumnName("desc_id");
            entity.Property(e => e.EmpId).HasColumnName("emp_id");
            entity.Property(e => e.EvaluatorId).HasColumnName("evaluator_id");
            entity.Property(e => e.Mark).HasColumnName("mark");
            entity.Property(e => e.RoleType).HasColumnName("role_type");
            entity.Property(e => e.SktId).HasColumnName("skt_id");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.TitleId).HasColumnName("title_id");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Cri).WithMany(p => p.MarkahPenilaians)
                .HasForeignKey(d => d.CriId)
                .HasConstraintName("FK_Markah_Penilaian_Criteria");

            entity.HasOne(d => d.Desc).WithMany(p => p.MarkahPenilaians)
                .HasForeignKey(d => d.DescId)
                .HasConstraintName("FK_Markah_Penilaian_Criteria_Description");

            entity.HasOne(d => d.RoleTypeNavigation).WithMany(p => p.MarkahPenilaians)
                .HasForeignKey(d => d.RoleType)
                .HasConstraintName("FK_Markah_Penilaian_Jenis_Peranan");

            entity.HasOne(d => d.Title).WithMany(p => p.MarkahPenilaians)
                .HasForeignKey(d => d.TitleId)
                .HasConstraintName("FK_Markah_Penilaian_Criteria_Title");
        });

        modelBuilder.Entity<RefCriterion>(entity =>
        {
            entity.ToTable("ref_Criteria");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CriId).HasColumnName("cri_id");
            entity.Property(e => e.DescId).HasColumnName("desc_id");
            entity.Property(e => e.TitleId).HasColumnName("title_id");

            entity.HasOne(d => d.Cri).WithMany(p => p.RefCriteria)
                .HasForeignKey(d => d.CriId)
                .HasConstraintName("FK_ref_Criteria_Criteria");

            entity.HasOne(d => d.Desc).WithMany(p => p.RefCriteria)
                .HasForeignKey(d => d.DescId)
                .HasConstraintName("FK_ref_Criteria_Criteria_Description");

            entity.HasOne(d => d.Title).WithMany(p => p.RefCriteria)
                .HasForeignKey(d => d.TitleId)
                .HasConstraintName("FK_ref_Criteria_Criteria_Title");
        });

        modelBuilder.Entity<StatusPenilaian>(entity =>
        {
            entity.ToTable("Status_Penilaian");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasColumnName("status");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
