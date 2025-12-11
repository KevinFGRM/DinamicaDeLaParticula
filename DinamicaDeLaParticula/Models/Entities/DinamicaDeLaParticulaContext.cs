using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace DinamicaDeLaParticula.Models.Entities;

public partial class DinamicaDeLaParticulaContext : DbContext
{
    public DinamicaDeLaParticulaContext()
    {
    }

    public DinamicaDeLaParticulaContext(DbContextOptions<DinamicaDeLaParticulaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Resultados> Resultados { get; set; }

    public virtual DbSet<Simulaciones> Simulaciones { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;user=root;password=root;database=DinamicaDeLaParticula", Microsoft.EntityFrameworkCore.ServerVersion.Parse("9.2.0-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Resultados>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("resultados");

            entity.HasIndex(e => e.SimulacionId, "SimulacionId");

            entity.Property(e => e.Aceleracion).HasColumnType("json");
            entity.Property(e => e.Fuerza).HasColumnType("json");
            entity.Property(e => e.PosX).HasColumnType("json");
            entity.Property(e => e.PosY).HasColumnType("json");
            entity.Property(e => e.Tiempo).HasColumnType("json");
            entity.Property(e => e.Velocidad).HasColumnType("json");

            entity.HasOne(d => d.Simulacion).WithMany(p => p.Resultados)
                .HasForeignKey(d => d.SimulacionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("resultados_ibfk_1");
        });

        modelBuilder.Entity<Simulaciones>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("simulaciones");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
