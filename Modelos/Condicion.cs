namespace StackAdvisor.Modelos
{
    public class Condicion
    {
        public string Variable { get; set; }
        public string ValorEsperado { get; set; }

        public Condicion(string variable, string valorEsperado)
        {
            Variable = variable;
            ValorEsperado = valorEsperado;
        }
    }
}