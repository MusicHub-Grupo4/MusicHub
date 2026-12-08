using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using MusicHub_2DT.Models;

namespace MusicHub_2DT.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Album> Album { get; set; }

    public virtual DbSet<Genero> Genero { get; set; }

    public virtual DbSet<Musica> Musica { get; set; }

    public virtual DbSet<Plano> Plano { get; set; }

    public virtual DbSet<Playlist> Playlist { get; set; }

    public virtual DbSet<PlaylistMusica> PlaylistMusica { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.IdAlbum).HasName("PK__Album__BF9C2A229B2CF269");

            entity.ToTable(tb => tb.HasTrigger("TR_Album_SomenteArtistaOuAdmin"));

            entity.HasIndex(e => new { e.IdAlbum, e.IdUsuario }, "UQ_Album_IdAlbum_IdUsuario").IsUnique();

            entity.Property(e => e.CapaUrl)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Descricao)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Album)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Album_Usuario");
        });

        modelBuilder.Entity<Genero>(entity =>
        {
            entity.HasKey(e => e.IdGenero).HasName("PK__Genero__0F834988BC233989");

            entity.HasIndex(e => e.Nome, "UQ__Genero__7D8FE3B29E7CA92E").IsUnique();

            entity.Property(e => e.Nome)
                .HasMaxLength(80)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Musica>(entity =>
        {
            entity.HasKey(e => e.IdMusica).HasName("PK__Musica__F026ACA780FDEA76");

            entity.ToTable(tb => tb.HasTrigger("TR_Musica_SomenteArtistaOuAdmin"));

            entity.HasIndex(e => new { e.IdAlbum, e.NumeroFaixa }, "UQ_Musica_Album_NumeroFaixa")
                .IsUnique()
                .HasFilter("([IdAlbum] IS NOT NULL AND [NumeroFaixa] IS NOT NULL)");

            entity.Property(e => e.ArquivoAudioUrl)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.CapaUrl)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.DataPublicacao).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Titulo)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.IdGeneroNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.IdGenero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Musica_Genero");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Musica_Usuario");

            entity.HasOne(d => d.Album).WithMany(p => p.Musica)
                .HasPrincipalKey(p => new { p.IdAlbum, p.IdUsuario })
                .HasForeignKey(d => new { d.IdAlbum, d.IdUsuario })
                .HasConstraintName("FK_Musica_Album_Usuario");
        });

        modelBuilder.Entity<Plano>(entity =>
        {
            entity.HasKey(e => e.IdPlano).HasName("PK__Plano__4C970C541CE3820F");

            entity.HasIndex(e => e.Nome, "UQ__Plano__7D8FE3B28BD5BD25").IsUnique();

            entity.Property(e => e.IdPlano).ValueGeneratedNever();
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.IdPlaylist).HasName("PK__Playlist__72ACF23B25D17564");

            entity.Property(e => e.CapaUrl)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.DataCriacao).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Descricao)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Playlist)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Playlist_Usuario");
        });

        modelBuilder.Entity<PlaylistMusica>(entity =>
        {
            entity.HasKey(e => e.IdPlaylistMusica).HasName("PK__Playlist__2FB02E3A836E82B3");

            entity.HasIndex(e => new { e.IdPlaylist, e.IdMusica }, "UQ_PlaylistMusica").IsUnique();

            entity.HasIndex(e => new { e.IdPlaylist, e.Ordem }, "UQ_PlaylistMusica_Ordem").IsUnique();

            entity.Property(e => e.DataAdicao).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.PlaylistMusica)
                .HasForeignKey(d => d.IdMusica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlaylistMusica_Musica");

            entity.HasOne(d => d.IdPlaylistNavigation).WithMany(p => p.PlaylistMusica)
                .HasForeignKey(d => d.IdPlaylist)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlaylistMusica_Playlist");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__5B65BF9739BB4B3B");

            entity.HasIndex(e => e.Email, "UQ__Usuario__A9D10534B911F050").IsUnique();

            entity.Property(e => e.Ativo).HasDefaultValue(true);
            entity.Property(e => e.Biografia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.DataCadastro).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Email)
                .HasMaxLength(180)
                .IsUnicode(false);
            entity.Property(e => e.FotoUrl)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(120)
                .IsUnicode(false);
            entity.Property(e => e.Senha)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.IdPlanoNavigation).WithMany(p => p.Usuario)
                .HasForeignKey(d => d.IdPlano)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuario_Plano");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
