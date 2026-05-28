using System;
using System.Collections.Generic;
using System.Text;
using AgroLinkIA.DOM.Entidades;
using AgroLinkIA.INF.Persistencia.Configuraciones;
using Microsoft.EntityFrameworkCore;
using AgroLinkIA.INF.Persistencia;

namespace AgroLinkIA.INF.Persistencia
{
    public static class DatosIniciales
    {
        public static async Task SembrarAsync(AgroLinkDbContext contexto)
        {
            await contexto.Database.EnsureCreatedAsync();

            if (!await contexto.EstadosCultivo.AnyAsync())
            {
                var estados = new List<EstadoCultivo>
                {
                    new EstadoCultivo { Nombre = "Activo",      Descripcion = "El cultivo está en crecimiento normal." },
                    new EstadoCultivo { Nombre = "En riesgo",   Descripcion = "El cultivo presenta algún problema o amenaza." },
                    new EstadoCultivo { Nombre = "En cosecha",  Descripcion = "El cultivo está listo o en proceso de cosecha." },
                    new EstadoCultivo { Nombre = "Finalizado",  Descripcion = "El ciclo del cultivo ha concluido." },
                    new EstadoCultivo { Nombre = "Planificado", Descripcion = "El cultivo está programado para sembrarse." }
                };
                await contexto.EstadosCultivo.AddRangeAsync(estados);
                await contexto.SaveChangesAsync();
                Console.WriteLine($"✅ {estados.Count} estados de cultivo insertados.");
            }

            if (!await contexto.TiposCultivo.AnyAsync())
            {
                var tipos = new List<TipoCultivo>
                {
                    new TipoCultivo { Nombre = "Cereal",      Descripcion = "Plantas cultivadas por sus granos (maíz, arroz, trigo)." },
                    new TipoCultivo { Nombre = "Tubérculo",   Descripcion = "Plantas con órganos subterráneos comestibles (papa, yuca)." },
                    new TipoCultivo { Nombre = "Fruta",       Descripcion = "Plantas productoras de frutas (aguacate, mango, banano)." },
                    new TipoCultivo { Nombre = "Estimulante", Descripcion = "Plantas con propiedades estimulantes (café, cacao)." },
                    new TipoCultivo { Nombre = "Industrial",  Descripcion = "Cultivos para uso industrial (caña de azúcar, palma, algodón)." },
                    new TipoCultivo { Nombre = "Hortaliza",   Descripcion = "Plantas comestibles de huerta (tomate, cebolla, zanahoria)." },
                    new TipoCultivo { Nombre = "Leguminosa",  Descripcion = "Plantas fijadoras de nitrógeno (frijol, soya)." }
                };
                await contexto.TiposCultivo.AddRangeAsync(tipos);
                await contexto.SaveChangesAsync();
                Console.WriteLine($"✅ {tipos.Count} tipos de cultivo insertados.");
            }

            if (!await contexto.Cultivos.AnyAsync())
            {
                Console.WriteLine("Sembrando datos iniciales de cultivos...");
                var cultivos = GeneradorDatos.GenerarCultivos(100);
                await contexto.Cultivos.AddRangeAsync(cultivos);
                await contexto.SaveChangesAsync();
                Console.WriteLine($"✅ {cultivos.Count} cultivos insertados correctamente.");
            }
        }
    }
}
