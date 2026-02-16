using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CyberDispatch.API.Models;

public partial class AppDbData : DbContext
{
    public AppDbData()
    {
    }

    public AppDbData(DbContextOptions<AppDbData> options)
        : base(options)
    {
    }

    public virtual DbSet<Affectation> Affectations { get; set; }

    public virtual DbSet<Developpeur> Developpeurs { get; set; }

    public virtual DbSet<Fichier> Fichiers { get; set; }

    public virtual DbSet<Historique> Historiques { get; set; }

    public virtual DbSet<Incident> Incidents { get; set; }

    public virtual DbSet<Langage> Langages { get; set; }

    public virtual DbSet<VueTableauBord> VueTableauBords { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=tcp:srv-incidents-bq2.database.windows.net,1433;Initial Catalog=db-incidents;Persist Security Info=False;User ID=db_admin; Password=mPsd34Dft67gf20rtFD;MultipleActiveResultSets=False; Encrypt=True;TrustServerCertificate=False; Connection Timeout= 30");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Affectation>(entity =>
        {
            entity.HasKey(e => new { e.IdCve, e.IdDev }).HasName("PK__AFFECTAT__ABC98C4ECCF8A94D");

            entity.ToTable("AFFECTATION");

            entity.Property(e => e.IdCve)
                .HasMaxLength(50)
                .HasColumnName("id_cve");
            entity.Property(e => e.IdDev).HasColumnName("id_dev");
            entity.Property(e => e.DateAffectation)
                .HasDefaultValueSql("(CONVERT([date],getdate()))")
                .HasColumnName("date_affectation");
            entity.Property(e => e.ScorePertinence).HasColumnName("score_pertinence");

            entity.HasOne(d => d.IdCveNavigation).WithMany(p => p.Affectations)
                .HasForeignKey(d => d.IdCve)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AFFECTATI__id_cv__05D8E0BE");

            entity.HasOne(d => d.IdDevNavigation).WithMany(p => p.Affectations)
                .HasForeignKey(d => d.IdDev)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AFFECTATI__id_de__06CD04F7");
        });

        modelBuilder.Entity<Developpeur>(entity =>
        {
            entity.HasKey(e => e.IdDev).HasName("PK__DEVELOPP__D5EA635608BCEF69");

            entity.ToTable("DEVELOPPEUR");

            entity.Property(e => e.IdDev).HasColumnName("id_dev");
            entity.Property(e => e.ChargeTravail)
                .HasDefaultValue(0)
                .HasColumnName("charge_travail");
            entity.Property(e => e.EstCertifieSecu)
                .HasDefaultValue(false)
                .HasColumnName("est_certifie_secu");
            entity.Property(e => e.NomDev)
                .HasMaxLength(100)
                .HasColumnName("nom");

            entity.HasMany(d => d.IdLangage).WithMany(p => p.IdDevs)
                .UsingEntity<Dictionary<string, object>>(
                    "Competence",
                    r => r.HasOne<Langage>().WithMany()
                        .HasForeignKey("IdLangage")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__COMPETENC__id_la__7D439ABD"),
                    l => l.HasOne<Developpeur>().WithMany()
                        .HasForeignKey("IdDev")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__COMPETENC__id_de__7C4F7684"),
                    j =>
                    {
                        j.HasKey("IdDev", "IdLangage").HasName("PK__COMPETEN__0C609637440048F2");
                        j.ToTable("COMPETENCE");
                        j.IndexerProperty<int>("IdDev").HasColumnName("id_dev");
                        j.IndexerProperty<int>("IdLangage").HasColumnName("id_langage");
                    });
        });

        modelBuilder.Entity<Fichier>(entity =>
        {
            entity.HasKey(e => e.IdFichier).HasName("PK__FICHIER__EB55C93B5EA2403C");

            entity.ToTable("FICHIER");

            entity.Property(e => e.IdFichier).HasColumnName("id_fichier");
            entity.Property(e => e.CheminFichier)
                .HasMaxLength(255)
                .HasColumnName("chemin_fichier");
        });

        modelBuilder.Entity<Historique>(entity =>
        {
            entity.HasKey(e => new { e.IdDev, e.IdFichier }).HasName("PK__HISTORIQ__7B5F3FC5D92ED907");

            entity.ToTable("HISTORIQUE");

            entity.Property(e => e.IdDev).HasColumnName("id_dev");
            entity.Property(e => e.IdFichier).HasColumnName("id_fichier");
            entity.Property(e => e.DateModif)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("date_modif");

            entity.HasOne(d => d.IdDevNavigation).WithMany(p => p.Historiques)
                .HasForeignKey(d => d.IdDev)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HISTORIQU__id_de__01142BA1");

            entity.HasOne(d => d.IdFichierNavigation).WithMany(p => p.Historiques)
                .HasForeignKey(d => d.IdFichier)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HISTORIQU__id_fi__02084FDA");
        });

        modelBuilder.Entity<Incident>(entity =>
        {
            entity.HasKey(e => e.IdCve).HasName("PK__INCIDENT__D6972A7B261E8B60");

            entity.ToTable("INCIDENT");

            entity.Property(e => e.IdCve)
                .HasMaxLength(50)
                .HasColumnName("id_cve");
            entity.Property(e => e.IdFichier).HasColumnName("id_fichier");
            entity.Property(e => e.IdLangage).HasColumnName("id_langage");
            entity.Property(e => e.ScoreCvss)
                .HasColumnType("decimal(3, 1)")
                .HasColumnName("score_cvss");

            entity.HasOne(d => d.IdFichierNavigation).WithMany(p => p.Incidents)
                .HasForeignKey(d => d.IdFichier)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__INCIDENT__id_fic__797309D9");

            entity.HasOne(d => d.IdLangageNavigation).WithMany(p => p.Incidents)
                .HasForeignKey(d => d.IdLangage)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__INCIDENT__id_lan__787EE5A0");
        });

        modelBuilder.Entity<Langage>(entity =>
        {
            entity.HasKey(e => e.IdLangage).HasName("PK__LANGAGE__98AF561CDCCD15D3");

            entity.ToTable("LANGAGE");

            entity.Property(e => e.IdLangage).HasColumnName("id_langage");
            entity.Property(e => e.NomLangage)
                .HasMaxLength(50)
                .HasColumnName("nom_langage");
        });

        modelBuilder.Entity<VueTableauBord>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Vue_Tableau_Bord");

            entity.Property(e => e.ChargeTickets).HasColumnName("Charge (Tickets)");
            entity.Property(e => e.CodeCve)
                .HasMaxLength(50)
                .HasColumnName("Code CVE");
            entity.Property(e => e.DateDAssignation).HasColumnName("Date d''Assignation");
            entity.Property(e => e.DéveloppeurAssigné)
                .HasMaxLength(100)
                .HasColumnName("Développeur Assigné");
            entity.Property(e => e.ExpertSécu)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("Expert Sécu");
            entity.Property(e => e.FichierVulnérable)
                .HasMaxLength(255)
                .HasColumnName("Fichier Vulnérable");
            entity.Property(e => e.Gravité).HasColumnType("decimal(3, 1)");
            entity.Property(e => e.Langage).HasMaxLength(50);
            entity.Property(e => e.ScoreDeMatching).HasColumnName("Score de Matching");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
