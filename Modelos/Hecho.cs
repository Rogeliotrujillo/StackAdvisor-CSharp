namespace StackAdvisor.Modelos
{
    public class Hecho
    {
        public string Nombre { get; set; }
        public string Valor { get; set; }

        public Hecho(string nombre, string valor)
        {
            Nombre = nombre;
            Valor = valor;
        }
    }
}