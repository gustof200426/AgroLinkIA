using System.Collections.Generic;

namespace AgroLinkIA.DOM.Entidades
{
    public class EstadoCultivo
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public string? Descripcion { get; set; }
        public ICollection<Cultivo> Cultivos { get; set; } = new List<Cultivo>();
    }
}
