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

    public virtual DbSet<Akaun> Akauns { get; set; }

    public virtual DbSet<Aktiviti> Aktivitis { get; set; }

    public virtual DbSet<Bahagian> Bahagians { get; set; }

    public virtual DbSet<JenisPetunjuk> JenisPetunjuks { get; set; }

    public virtual DbSet<KategoriPenilaian> KategoriPenilaians { get; set; }

    public virtual DbSet<Kontrak> Kontraks { get; set; }

    public virtual DbSet<Kriterium> Kriteria { get; set; }

    public virtual DbSet<Lampiran> Lampirans { get; set; }

    public virtual DbSet<MarkahKeseluruhan> MarkahKeseluruhans { get; set; }

    public virtual DbSet<MarkahSoalan> MarkahSoalans { get; set; }

    public virtual DbSet<Pegawai> Pegawais { get; set; }

    public virtual DbSet<PegawaiDinilai> PegawaiDinilais { get; set; }

    public virtual DbSet<Penilaian> Penilaians { get; set; }

    public virtual DbSet<Peranan> Peranans { get; set; }

    public virtual DbSet<PetunjukPrestasi> PetunjukPrestasis { get; set; }

    public virtual DbSet<PurataHistory> PurataHistories { get; set; }

    public virtual DbSet<Puratum> Purata { get; set; }

    public virtual DbSet<SasaranKerja> SasaranKerjas { get; set; }

    public virtual DbSet<Soalan> Soalans { get; set; }

    public virtual DbSet<SoalanDiskripsi> SoalanDiskripsis { get; set; }

    public virtual DbSet<StatusPenilaian> StatusPenilaians { get; set; }

    public virtual DbSet<UlasanPenilaian> UlasanPenilaians { get; set; }

    public virtual DbSet<Unit> Units { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=BGAUTMAMELIAL3;Initial Catalog=MyLnpk; Trusted_Connection=true;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Akaun>(entity =>
        {
            entity.ToTable("Akaun");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.NoKp)
                .HasMaxLength(20)
                .HasColumnName("noKP");
            entity.Property(e => e.PasswordHash).HasMaxLength(250);
            entity.Property(e => e.PasswordSalt).HasMaxLength(250);
        });

        modelBuilder.Entity<Aktiviti>(entity =>
        {
            entity.HasKey(e => e.IdAktiviti);

            entity.ToTable("Aktiviti");

            entity.Property(e => e.IdAktiviti).HasColumnName("idAktiviti");
            entity.Property(e => e.Aktiviti1).HasColumnName("aktiviti");
            entity.Property(e => e.IdSkt).HasColumnName("idSkt");

            entity.HasOne(d => d.IdSktNavigation).WithMany(p => p.Aktivitis)
                .HasForeignKey(d => d.IdSkt)
                .HasConstraintName("FK_Aktiviti_Sasaran_Kerja");
        });

        modelBuilder.Entity<Bahagian>(entity =>
        {
            entity.HasKey(e => e.IdBahagian);

            entity.ToTable("Bahagian");

            entity.Property(e => e.IdBahagian)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("idBahagian");
            entity.Property(e => e.Instant)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("instant");
            entity.Property(e => e.NamaBahagian)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("namaBahagian");
            entity.Property(e => e.Status).HasColumnName("status");
        });

        modelBuilder.Entity<JenisPetunjuk>(entity =>
        {
            entity.HasKey(e => e.IdJenis);

            entity.ToTable("Jenis_Petunjuk");

            entity.Property(e => e.IdJenis).HasColumnName("idJenis");
            entity.Property(e => e.Jenis)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("jenis");
            entity.Property(e => e.Status).HasColumnName("status");
        });

        modelBuilder.Entity<KategoriPenilaian>(entity =>
        {
            entity.HasKey(e => e.IdKategori);

            entity.ToTable("Kategori_Penilaian");

            entity.Property(e => e.Kategori)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("kategori");
            entity.Property(e => e.Status).HasColumnName("status");
        });

        modelBuilder.Entity<Kontrak>(entity =>
        {
            entity.HasKey(e => e.IdKontrak);

            entity.ToTable("Kontrak");

            entity.Property(e => e.IdKontrak).HasColumnName("idKontrak");
            entity.Property(e => e.IdPyd).HasColumnName("idPyd");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.Tahun).HasColumnName("tahun");
            entity.Property(e => e.TarikhAkhirKontrak).HasColumnName("tarikhAkhirKontrak");
            entity.Property(e => e.TarikhMulaKontrak).HasColumnName("tarikhMulaKontrak");

            entity.HasOne(d => d.IdPydNavigation).WithMany(p => p.Kontraks)
                .HasForeignKey(d => d.IdPyd)
                .HasConstraintName("FK_Kontrak_Pegawai_Dinilai");
        });

        modelBuilder.Entity<Kriterium>(entity =>
        {
            entity.HasKey(e => e.IdKriteria).HasName("PK_Criteria");

            entity.Property(e => e.IdKriteria).HasColumnName("idKriteria");
            entity.Property(e => e.Instant)
                .HasMaxLength(5)
                .HasColumnName("instant");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Tajuk)
                .HasMaxLength(250)
                .HasColumnName("tajuk");
        });

        modelBuilder.Entity<Lampiran>(entity =>
        {
            entity.HasKey(e => e.IdLampiran);

            entity.ToTable("Lampiran");

            entity.Property(e => e.IdLampiran).HasColumnName("idLampiran");
            entity.Property(e => e.FailPath)
                .HasMaxLength(250)
                .HasColumnName("failPath");
            entity.Property(e => e.IdAktiviti).HasColumnName("idAktiviti");
            entity.Property(e => e.NamaFail)
                .HasMaxLength(100)
                .HasColumnName("namaFail");
            entity.Property(e => e.UploadDate)
                .HasColumnType("datetime")
                .HasColumnName("uploadDate");

            entity.HasOne(d => d.IdAktivitiNavigation).WithMany(p => p.Lampirans)
                .HasForeignKey(d => d.IdAktiviti)
                .HasConstraintName("FK_Lampiran_Aktiviti");
        });

        modelBuilder.Entity<MarkahKeseluruhan>(entity =>
        {
            entity.HasKey(e => e.IdMarkahKeseluruhan);

            entity.ToTable("Markah_Keseluruhan");

            entity.Property(e => e.IdMarkahKeseluruhan).HasColumnName("idMarkahKeseluruhan");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.IdPenilaian).HasColumnName("idPenilaian");
            entity.Property(e => e.JumlahMarkah)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("jumlahMarkah");
            entity.Property(e => e.UpdateAt)
                .HasColumnType("datetime")
                .HasColumnName("updateAt");

            entity.HasOne(d => d.IdPenilaianNavigation).WithMany(p => p.MarkahKeseluruhans)
                .HasForeignKey(d => d.IdPenilaian)
                .HasConstraintName("FK_Markah_Keseluruhan_Penilaian");
        });

        modelBuilder.Entity<MarkahSoalan>(entity =>
        {
            entity.HasKey(e => e.IdMarkahSoalan);

            entity.ToTable("Markah_Soalan", tb => tb.HasTrigger("trg_UpdateMarkahKeseluruhan"));

            entity.Property(e => e.IdMarkahSoalan).HasColumnName("idMarkahSoalan");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.IdPenilaian).HasColumnName("idPenilaian");
            entity.Property(e => e.IdSoalan).HasColumnName("idSoalan");
            entity.Property(e => e.Markah).HasColumnName("markah");
            entity.Property(e => e.UpdateAt)
                .HasColumnType("datetime")
                .HasColumnName("updateAt");

            entity.HasOne(d => d.IdPenilaianNavigation).WithMany(p => p.MarkahSoalans)
                .HasForeignKey(d => d.IdPenilaian)
                .HasConstraintName("FK_Markah_Soalan_Penilaian");

            entity.HasOne(d => d.IdSoalanNavigation).WithMany(p => p.MarkahSoalans)
                .HasForeignKey(d => d.IdSoalan)
                .HasConstraintName("FK_Markah_Soalan_Soalan");
        });

        modelBuilder.Entity<Pegawai>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Pegawai_1");

            entity.ToTable("Pegawai");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.Emel)
                .HasMaxLength(100)
                .HasColumnName("emel");
            entity.Property(e => e.GredDisandang)
                .HasMaxLength(10)
                .HasColumnName("gredDisandang");
            entity.Property(e => e.GredHakiki)
                .HasMaxLength(10)
                .HasColumnName("gredHakiki");
            entity.Property(e => e.IdBahagian)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("idBahagian");
            entity.Property(e => e.IdUnit)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("idUnit");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.Kementerian)
                .HasMaxLength(100)
                .HasColumnName("kementerian");
            entity.Property(e => e.Nama)
                .HasMaxLength(100)
                .HasColumnName("nama");
            entity.Property(e => e.NamaJawatan)
                .HasMaxLength(100)
                .HasColumnName("namaJawatan");
            entity.Property(e => e.NoFail)
                .HasMaxLength(255)
                .HasColumnName("noFail");
            entity.Property(e => e.NoKp)
                .HasMaxLength(20)
                .HasColumnName("noKP");
            entity.Property(e => e.SkimPerkhidmatan)
                .HasMaxLength(100)
                .HasColumnName("skimPerkhidmatan");

            entity.HasOne(d => d.IdBahagianNavigation).WithMany(p => p.Pegawais)
                .HasForeignKey(d => d.IdBahagian)
                .HasConstraintName("FK_Pegawai_Bahagian");

            entity.HasOne(d => d.IdUnitNavigation).WithMany(p => p.Pegawais)
                .HasForeignKey(d => d.IdUnit)
                .HasConstraintName("FK_Pegawai_Unit");
        });

        modelBuilder.Entity<PegawaiDinilai>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Pegawai");

            entity.ToTable("Pegawai_Dinilai");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.Emel)
                .HasMaxLength(100)
                .HasColumnName("emel");
            entity.Property(e => e.GredDisandang)
                .HasMaxLength(10)
                .HasColumnName("gredDisandang");
            entity.Property(e => e.GredHakiki)
                .HasMaxLength(10)
                .HasColumnName("gredHakiki");
            entity.Property(e => e.IdPpk).HasColumnName("idPPK");
            entity.Property(e => e.IdPpp).HasColumnName("idPPP");
            entity.Property(e => e.IdUnit)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("idUnit");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.Nama)
                .HasMaxLength(100)
                .HasColumnName("nama");
            entity.Property(e => e.NamaJawatan)
                .HasMaxLength(100)
                .HasColumnName("namaJawatan");
            entity.Property(e => e.NoKp)
                .HasMaxLength(20)
                .HasColumnName("noKP");
            entity.Property(e => e.SkimPerkhidmatan)
                .HasMaxLength(100)
                .HasColumnName("skimPerkhidmatan");
            entity.Property(e => e.TarikhAkhirKontrak).HasColumnName("tarikhAkhirKontrak");
            entity.Property(e => e.TarikhMulaKontrak).HasColumnName("tarikhMulaKontrak");
            entity.Property(e => e.TempatBertugas)
                .HasMaxLength(10)
                .HasColumnName("tempatBertugas");

            entity.HasOne(d => d.IdUnitNavigation).WithMany(p => p.PegawaiDinilais)
                .HasForeignKey(d => d.IdUnit)
                .HasConstraintName("FK_Pegawai_Dinilai_Unit");
        });

        modelBuilder.Entity<Penilaian>(entity =>
        {
            entity.HasKey(e => e.IdPenilaian);

            entity.ToTable("Penilaian");

            entity.Property(e => e.IdPenilaian).HasColumnName("idPenilaian");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.IdPegawaiPenilai).HasColumnName("idPegawaiPenilai");
            entity.Property(e => e.IdSkt).HasColumnName("idSkt");
            entity.Property(e => e.UpdateAt)
                .HasColumnType("datetime")
                .HasColumnName("updateAt");

            entity.HasOne(d => d.IdSktNavigation).WithMany(p => p.Penilaians)
                .HasForeignKey(d => d.IdSkt)
                .HasConstraintName("FK_Penilaian_Sasaran_Kerja");
        });

        modelBuilder.Entity<Peranan>(entity =>
        {
            entity.HasKey(e => e.IdPeranan).HasName("PK_Jenis_Peranan");

            entity.ToTable("Peranan");

            entity.Property(e => e.IdPeranan).HasColumnName("idPeranan");
            entity.Property(e => e.Kod)
                .HasMaxLength(10)
                .HasColumnName("kod");
            entity.Property(e => e.Nama)
                .HasMaxLength(100)
                .HasColumnName("nama");
            entity.Property(e => e.Status).HasColumnName("status");
        });

        modelBuilder.Entity<PetunjukPrestasi>(entity =>
        {
            entity.HasKey(e => e.IdPprestasi);

            entity.ToTable("Petunjuk_Prestasi");

            entity.Property(e => e.IdPprestasi).HasColumnName("idPPrestasi");
            entity.Property(e => e.IdAktiviti).HasColumnName("idAktiviti");
            entity.Property(e => e.JenisPetunjuk).HasColumnName("jenisPetunjuk");
            entity.Property(e => e.Keterangan).HasColumnName("keterangan");
            entity.Property(e => e.PencapaianSebenar).HasColumnName("pencapaianSebenar");
            entity.Property(e => e.SasaranKerja).HasColumnName("sasaranKerja");
            entity.Property(e => e.Ulasan).HasColumnName("ulasan");

            entity.HasOne(d => d.IdAktivitiNavigation).WithMany(p => p.PetunjukPrestasis)
                .HasForeignKey(d => d.IdAktiviti)
                .HasConstraintName("FK_Petunjuk_Prestasi_Aktiviti");

            entity.HasOne(d => d.JenisPetunjukNavigation).WithMany(p => p.PetunjukPrestasis)
                .HasForeignKey(d => d.JenisPetunjuk)
                .HasConstraintName("FK_Petunjuk_Prestasi_Jenis_Petunjuk");
        });

        modelBuilder.Entity<PurataHistory>(entity =>
        {
            entity.HasKey(e => e.IdHistory);

            entity.ToTable("Purata_History");

            entity.Property(e => e.IdHistory).HasColumnName("idHistory");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.CreatedBy).HasColumnName("createdBy");
            entity.Property(e => e.MarkahPurata).HasColumnName("markahPurata");
            entity.Property(e => e.PurataDiguna).HasColumnName("purataDiguna");
            entity.Property(e => e.PurataTambahan).HasColumnName("purataTambahan");
            entity.Property(e => e.Remark)
                .HasMaxLength(250)
                .HasColumnName("remark");
        });

        modelBuilder.Entity<Puratum>(entity =>
        {
            entity.HasKey(e => e.IdPurata);

            entity.Property(e => e.IdPurata).HasColumnName("idPurata");
            entity.Property(e => e.IdHistoryLatest).HasColumnName("idHistoryLatest");
            entity.Property(e => e.IdSkt).HasColumnName("idSkt");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updatedAt");

            entity.HasOne(d => d.IdHistoryLatestNavigation).WithMany(p => p.Purata)
                .HasForeignKey(d => d.IdHistoryLatest)
                .HasConstraintName("FK_Purata_Purata_History");

            entity.HasOne(d => d.IdSktNavigation).WithMany(p => p.Purata)
                .HasForeignKey(d => d.IdSkt)
                .HasConstraintName("FK_Purata_Sasaran_Kerja");
        });

        modelBuilder.Entity<SasaranKerja>(entity =>
        {
            entity.HasKey(e => e.IdSkt);

            entity.ToTable("Sasaran_Kerja");

            entity.Property(e => e.IdSkt).HasColumnName("idSkt");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.IdPpk).HasColumnName("idPPK");
            entity.Property(e => e.IdPpp).HasColumnName("idPPP");
            entity.Property(e => e.IdPyd).HasColumnName("idPyd");
            entity.Property(e => e.IdStatus).HasColumnName("idStatus");
            entity.Property(e => e.IdkategoriPenilaian).HasColumnName("idkategoriPenilaian");
            entity.Property(e => e.TahunPenilaian).HasColumnName("tahunPenilaian");
            entity.Property(e => e.TarikhHantar)
                .HasColumnType("datetime")
                .HasColumnName("tarikhHantar");
            entity.Property(e => e.TarikhSah)
                .HasColumnType("datetime")
                .HasColumnName("tarikhSah");
            entity.Property(e => e.UpdateAt)
                .HasColumnType("datetime")
                .HasColumnName("updateAt");

            entity.HasOne(d => d.IdPydNavigation).WithMany(p => p.SasaranKerjas)
                .HasForeignKey(d => d.IdPyd)
                .HasConstraintName("FK_Sasaran_Kerja_Pegawai_Dinilai");

            entity.HasOne(d => d.IdStatusNavigation).WithMany(p => p.SasaranKerjas)
                .HasForeignKey(d => d.IdStatus)
                .HasConstraintName("FK_Sasaran_Kerja_Status_Penilaian");

            entity.HasOne(d => d.IdkategoriPenilaianNavigation).WithMany(p => p.SasaranKerjas)
                .HasForeignKey(d => d.IdkategoriPenilaian)
                .HasConstraintName("FK_Sasaran_Kerja_Kategori_Penilaian");
        });

        modelBuilder.Entity<Soalan>(entity =>
        {
            entity.HasKey(e => e.IdSoalan).HasName("PK_Criteria_Title");

            entity.ToTable("Soalan");

            entity.Property(e => e.IdSoalan).HasColumnName("idSoalan");
            entity.Property(e => e.IdKriteria).HasColumnName("idKriteria");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Tajuk)
                .HasMaxLength(50)
                .HasColumnName("tajuk");

            entity.HasOne(d => d.IdKriteriaNavigation).WithMany(p => p.Soalans)
                .HasForeignKey(d => d.IdKriteria)
                .HasConstraintName("FK_Soalan_Kriteria");
        });

        modelBuilder.Entity<SoalanDiskripsi>(entity =>
        {
            entity.HasKey(e => e.IdSoalanDis).HasName("PK_Criteria_Description");

            entity.ToTable("Soalan_Diskripsi");

            entity.Property(e => e.IdSoalanDis).HasColumnName("idSoalanDis");
            entity.Property(e => e.Diskripsi)
                .HasMaxLength(500)
                .HasColumnName("diskripsi");
            entity.Property(e => e.IdSoalan).HasColumnName("idSoalan");
            entity.Property(e => e.Status).HasColumnName("status");

            entity.HasOne(d => d.IdSoalanNavigation).WithMany(p => p.SoalanDiskripsis)
                .HasForeignKey(d => d.IdSoalan)
                .HasConstraintName("FK_Soalan_Diskripsi_Soalan");
        });

        modelBuilder.Entity<StatusPenilaian>(entity =>
        {
            entity.ToTable("Status_Penilaian");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.NamaStatus)
                .HasMaxLength(50)
                .HasColumnName("namaStatus");
        });

        modelBuilder.Entity<UlasanPenilaian>(entity =>
        {
            entity.HasKey(e => e.IdUlasanPenilaian);

            entity.ToTable("Ulasan_Penilaian");

            entity.Property(e => e.IdUlasanPenilaian).HasColumnName("idUlasanPenilaian");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.IdPenilaian).HasColumnName("idPenilaian");
            entity.Property(e => e.TarikhSahUlasan)
                .HasColumnType("datetime")
                .HasColumnName("tarikhSahUlasan");
            entity.Property(e => e.TempohPengawasan).HasColumnName("tempohPengawasan");
            entity.Property(e => e.Ulasan).HasColumnName("ulasan");
            entity.Property(e => e.UpdateAt)
                .HasColumnType("datetime")
                .HasColumnName("updateAt");

            entity.HasOne(d => d.IdPenilaianNavigation).WithMany(p => p.UlasanPenilaians)
                .HasForeignKey(d => d.IdPenilaian)
                .HasConstraintName("FK_Ulasan_Penilaian_Penilaian");
        });

        modelBuilder.Entity<Unit>(entity =>
        {
            entity.ToTable("Unit");

            entity.Property(e => e.Id)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("id");
            entity.Property(e => e.Instant)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("instant");
            entity.Property(e => e.NamaUnit)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("namaUnit");
            entity.Property(e => e.Status).HasColumnName("status");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
