using System;
using System.Collections.Generic;
using System.Text;
using AgroLinkIA.DOM.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroLinkIA.INF.Persistencia.Configuraciones
{
    public class CultivoConfiguracion : IEntityTypeConfiguration<Cultivo>
    {
        public void Configure(EntityTypeBuilder<Cultivo> builder)
        {
            builder.ToTable("Cultivos");

            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).ValueGeneratedOnAdd();

            builder.Property(c => c.Nombre).IsRequired().HasMaxLength(150);
            builder.Property(c => c.Variedad).HasMaxLength(100);
            builder.Property(c => c.HectareasSembradas).HasColumnType("decimal(10,2)");
            builder.Property(c => c.Notas).HasMaxLength(500);
            builder.Property(c => c.ColorHex).IsRequired().HasMaxLength(10).HasDefaultValue("#1D9E75");
            builder.Property(c => c.ZonaGeografica).HasMaxLength(100);
            builder.Property(c => c.FechaRegistro).HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.HasOne(c => c.TipoCultivo)
                   .WithMany(t => t.Cultivos)
                   .HasForeignKey(c => c.TipoCultivoId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.EstadoCultivo)
                   .WithMany(e => e.Cultivos)
                   .HasForeignKey(c => c.EstadoCultivoId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
