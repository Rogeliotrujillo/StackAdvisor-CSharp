using System.Collections.Generic;

namespace StackAdvisor.Modelos
{
    public class Regla
    {
        public string Id { get; set; }
        public List<Condicion> Condiciones { get; set; }
        public string VariableConclusion { get; set; }
        public string ValorConclusion { get; set; }
        public int Prioridad { get; set; }
        public string Explicacion { get; set; }
        public string Fuente { get; set; }

        public Regla(string id, List<Condicion> condiciones, string variableConclusion, string valorConclusion, int prioridad, string explicacion, string fuente)
        {
            Id = id;
            Condiciones = condiciones;
            VariableConclusion = variableConclusion;
            ValorConclusion = valorConclusion;
            Prioridad = prioridad;
            Explicacion = explicacion;
            Fuente = fuente;
        }
    }
}