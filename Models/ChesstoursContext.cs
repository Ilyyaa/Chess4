using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace Chess4.Models;

public partial class ChesstoursContext : IdentityDbContext<IdentityUser, IdentityRole, string>
{
    public ChesstoursContext()
    {
    }

    public ChesstoursContext(DbContextOptions<ChesstoursContext> options)
        : base(options)
    {
    }

    public DbSet<TournamentTable> TournamentTables { get; set; }

    public virtual DbSet<Game> Games { get; set; }

    public virtual DbSet<Player> Players { get; set; }

    public virtual DbSet<Playertournament> Playertournaments { get; set; }

    public virtual DbSet<Result> Results { get; set; }

    public virtual DbSet<Round> Rounds { get; set; }

    public virtual DbSet<Tournament> Tournaments { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=chesstours;Username=postgres;Password=admin");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<TournamentTable>(entity =>
        {
            entity.HasNoKey();
        }
        );
        modelBuilder.Entity<Game>(entity =>
        {
            entity.HasKey(e => e.Idgame).HasName("game_pkey");

            entity.ToTable("game", "chess");

            entity.Property(e => e.Idgame).HasColumnName("idgame");
            entity.Property(e => e.Idblackplayer).HasColumnName("idblackplayer");
            entity.Property(e => e.Idresult).HasColumnName("idresult");
            entity.Property(e => e.Idround).HasColumnName("idround");
            entity.Property(e => e.Idwhiteplayer).HasColumnName("idwhiteplayer");

            entity.HasOne(d => d.IdblackplayerNavigation).WithMany(p => p.GameIdblackplayerNavigations)
                .HasForeignKey(d => d.Idblackplayer)
                .HasConstraintName("game_idblackplayer_fkey");

            entity.HasOne(d => d.IdresultNavigation).WithMany(p => p.Games)
                .HasForeignKey(d => d.Idresult)
                .HasConstraintName("game_idresult_fkey");

            entity.HasOne(d => d.IdroundNavigation).WithMany(p => p.Games)
                .HasForeignKey(d => d.Idround)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("game_idround_fkey");

            entity.HasOne(d => d.IdwhiteplayerNavigation).WithMany(p => p.GameIdwhiteplayerNavigations)
                .HasForeignKey(d => d.Idwhiteplayer)
                .HasConstraintName("game_idwhiteplayer_fkey");
        });

        modelBuilder.Entity<Player>(entity =>
        {
            entity.HasKey(e => e.Idplayer).HasName("player_pkey");

            entity.ToTable("player", "chess");

            entity.Property(e => e.Idplayer).HasColumnName("idplayer");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
            entity.Property(e => e.Phonenumber)
                .HasMaxLength(30)
                .HasColumnName("phonenumber");
            entity.Property(e => e.Rating).HasColumnName("rating");
        });

        modelBuilder.Entity<Playertournament>(entity =>
        {
            entity.HasKey(e => e.Idplayertournament).HasName("playertournament_pkey");

            entity.ToTable("playertournament", "chess");

            entity.HasIndex(e => new { e.Idplayer, e.Idtournament }, "playertournament_idplayer_idtournament_key").IsUnique();

            entity.Property(e => e.Idplayertournament).HasColumnName("idplayertournament");
            entity.Property(e => e.Idplayer).HasColumnName("idplayer");
            entity.Property(e => e.Idtournament).HasColumnName("idtournament");
            entity.Property(e => e.Score)
                .HasDefaultValue(0)
                .HasColumnName("score");
            entity.Property(e => e.Sonnebornberger)
                .HasDefaultValue(0)
                .HasColumnName("sonnebornberger");

            entity.HasOne(d => d.IdplayerNavigation).WithMany(p => p.Playertournaments)
                .HasForeignKey(d => d.Idplayer)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("playertournament_idplayer_fkey");

            entity.HasOne(d => d.IdtournamentNavigation).WithMany(p => p.Playertournaments)
                .HasForeignKey(d => d.Idtournament)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("playertournament_idtournament_fkey");
        });

        modelBuilder.Entity<Result>(entity =>
        {
            entity.HasKey(e => e.Idresult).HasName("result_pkey");

            entity.ToTable("result", "chess");

            entity.HasIndex(e => e.Result1, "result_result_key").IsUnique();

            entity.Property(e => e.Idresult).HasColumnName("idresult");
            entity.Property(e => e.Result1)
                .HasMaxLength(10)
                .HasColumnName("result");
        });

        modelBuilder.Entity<Round>(entity =>
        {
            entity.HasKey(e => e.Idround).HasName("round_pkey");

            entity.ToTable("round", "chess");

            entity.Property(e => e.Idround).HasColumnName("idround");
            entity.Property(e => e.Idtournament).HasColumnName("idtournament");

            entity.HasOne(d => d.IdtournamentNavigation).WithMany(p => p.Rounds)
                .HasForeignKey(d => d.Idtournament)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("round_idtournament_fkey");
        });

        modelBuilder.Entity<Tournament>(entity =>
        {
            entity.HasKey(e => e.Idtournament).HasName("tournament_pkey");

            entity.ToTable("tournament", "chess");

            entity.HasIndex(e => e.Name, "tournament_name_key").IsUnique();

            entity.Property(e => e.Idtournament).HasColumnName("idtournament");
            entity.Property(e => e.Enddate).HasColumnName("enddate");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
            entity.Property(e => e.Startdate).HasColumnName("startdate");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
