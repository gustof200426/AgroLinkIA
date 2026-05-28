using System;
using System.Collections.Generic;
using System.Text;

namespace AgroLinkIA.DOM.Entidades
{
    public class Cultivo
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public string? Variedad { get; set; }
        public decimal HectareasSembradas { get; set; }
        public DateTime FechaSiembra { get; set; }
        public DateTime? FechaCosechaEstimada { get; set; }
        public int TipoCultivoId { get; set; }
        public TipoCultivo? TipoCultivo { get; set; }
        public int EstadoCultivoId { get; set; }
        public EstadoCultivo? EstadoCultivo { get; set; }
        public string? Notas { get; set; }
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        public string ColorHex { get; set; } = "#1D9E75";
        public string? ZonaGeografica { get; set; }
    }
}
