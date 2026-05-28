using AgroLinkIA.DOM.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroLinkIA.INF.Persistencia.Configuraciones
{
    public class EstadoCultivoConfiguracion : IEntityTypeConfiguration<EstadoCultivo>
    {
        public void Configure(EntityTypeBuilder<EstadoCultivo> builder)
        {
            builder.ToTable("EstadosCultivo");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).ValueGeneratedOnAdd();
            builder.Property(e => e.Nombre).IsRequired().HasMaxLength(50);
            builder.Property(e => e.Descripcion).HasMaxLength(200);
            builder.HasIndex(e => e.Nombre).IsUnique();
        }
    }
}
