using System;
using System.Collections.Generic;
using System.Linq;

namespace StackAdvisor.Modelos
{
    public class MotorInferencia
    {
        private List<Regla> _baseDeConocimiento;

        public MotorInferencia(List<Regla> baseDeConocimiento)
        {
            _baseDeConocimiento = baseDeConocimiento;
        }

        // Método principal que ejecuta la inferencia
        public Dictionary<string, string> Inferir(Dictionary<string, string> hechosIniciales, List<Regla> traza)
        {
            // Copiamos los hechos iniciales para no modificar los originales
            Dictionary<string, string> hechos = new Dictionary<string, string>(hechosIniciales);

            // Ordenamos las reglas: primero por prioridad (mayor a menor), 
            // y en caso de empate, por ID (menor a mayor)
            var reglasOrdenadas = _baseDeConocimiento
                .OrderByDescending(r => r.Prioridad)
                .ThenBy(r => r.Id)
                .ToList();

            bool seActivoAlgunaRegla = true;

            // Encadenamiento hacia adelante
            while (seActivoAlgunaRegla)
            {
                seActivoAlgunaRegla = false;

                foreach (var regla in reglasOrdenadas)
                {
                    // Si la regla ya está en la traza, la saltamos (evitar activaciones repetidas)
                    if (traza.Any(r => r.Id == regla.Id)) continue;

                    // Evaluamos si TODAS las condiciones de la regla se cumplen
                    if (EvaluarRegla(regla, hechos))
                    {
                        // Si se cumple, agregamos la conclusión a los hechos
                        // Si el hecho ya existe con un valor diferente, lo actualizamos
                        hechos[regla.VariableConclusion] = regla.ValorConclusion;

                        // Guardamos la regla en la traza
                        traza.Add(regla);

                        // Marcamos que al menos una regla se activó para volver a iterar
                        seActivoAlgunaRegla = true;

                        // Opcional: Romper el foreach si quieres que evalúe de nuevo desde la regla 1.
                        // Como las reglas ya están ordenadas por prioridad, podemos seguir con el bucle.
                    }
                }
            }

            return hechos;
        }

        // Evalúa si una regla específica se cumple según los hechos actuales
        private bool EvaluarRegla(Regla regla, Dictionary<string, string> hechos)
        {
            foreach (var condicion in regla.Condiciones)
            {
                // Si el hecho no existe en el diccionario, la condición no se cumple
                if (!hechos.ContainsKey(condicion.Variable))
                {
                    return false;
                }

                string valorActual = hechos[condicion.Variable];

                // Evaluamos si el valor actual coincide con el esperado
                // Usamos ToLower para evitar problemas de mayúsculas/minúsculas
                if (!valorActual.Equals(condicion.ValorEsperado, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            // Si pasó todas las condiciones, la regla se cumple
            return true;
        }
    }
}