using System;
using System.Collections.Generic;

namespace StackAdvisor.Modelos
{
    public class Consulta
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string TipoProyecto { get; set; }
        public string Estado { get; set; }
        public Dictionary<string, string> Hechos { get; set; }
        public Dictionary<string, string> Resultados { get; set; }
        public List<Regla> Traza { get; set; }

        public Consulta()
        {
            Hechos = new Dictionary<string, string>();
            Resultados = new Dictionary<string, string>();
            Traza = new List<Regla>();
        }
    }
}