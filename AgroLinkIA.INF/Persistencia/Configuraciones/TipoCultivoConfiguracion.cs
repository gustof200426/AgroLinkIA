using AgroLinkIA.DOM.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroLinkIA.INF.Persistencia.Configuraciones
{
    public class TipoCultivoConfiguracion : IEntityTypeConfiguration<TipoCultivo>
    {
        public void Configure(EntityTypeBuilder<TipoCultivo> builder)
        {
            builder.ToTable("TiposCultivo");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id).ValueGeneratedOnAdd();
            builder.Property(t => t.Nombre).IsRequired().HasMaxLength(100);
            builder.Property(t => t.Descripcion).HasMaxLength(200);
            builder.HasIndex(t => t.Nombre).IsUnique();
        }
    }
}
