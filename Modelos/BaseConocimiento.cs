using System.Collections.Generic;

namespace StackAdvisor.Modelos
{
    public static class BaseConocimiento
    {
        public static List<Regla> ObtenerReglas()
        {
            var reglas = new List<Regla>();

            // =====================================================================
            // BLOQUE 1: REGLAS DE FRONTEND (R01 - R05)
            // =====================================================================
            // R01: SEO -> SSR
            reglas.Add(new Regla("R01", new List<Condicion> { new Condicion("tipo_proyecto", "e-commerce"), new Condicion("necesita_seo", "sí") }, "tipo_frontend", "SSR", 9, "Proyectos con SEO necesitan SSR", "State of JS 2024"));
            reglas.Add(new Regla("R01b", new List<Condicion> { new Condicion("tipo_proyecto", "blog"), new Condicion("necesita_seo", "sí") }, "tipo_frontend", "SSR", 9, "Proyectos con SEO necesitan SSR", "State of JS 2024"));
            reglas.Add(new Regla("R01c", new List<Condicion> { new Condicion("tipo_proyecto", "landing"), new Condicion("necesita_seo", "sí") }, "tipo_frontend", "SSR", 9, "Proyectos con SEO necesitan SSR", "State of JS 2024"));

            // R02: Sin SEO -> SPA
            reglas.Add(new Regla("R02", new List<Condicion> { new Condicion("tipo_proyecto", "dashboard"), new Condicion("necesita_seo", "no") }, "tipo_frontend", "SPA", 8, "Apps interactivas sin SEO funcionan como SPA", "ThoughtWorks Radar"));
            reglas.Add(new Regla("R02b", new List<Condicion> { new Condicion("tipo_proyecto", "red social"), new Condicion("necesita_seo", "no") }, "tipo_frontend", "SPA", 8, "Apps interactivas sin SEO funcionan como SPA", "ThoughtWorks Radar"));
            reglas.Add(new Regla("R02c", new List<Condicion> { new Condicion("tipo_proyecto", "SaaS"), new Condicion("necesita_seo", "no") }, "tipo_frontend", "SPA", 8, "Apps interactivas sin SEO funcionan como SPA", "ThoughtWorks Radar"));

            // R03 - R05: Frameworks y Hosting Frontend
            reglas.Add(new Regla("R03", new List<Condicion> { new Condicion("tipo_frontend", "SSR"), new Condicion("presupuesto", "bajo") }, "framework_frontend", "Next.js", 8, "SSR con presupuesto bajo usa Next.js", "Documentación oficial de Next.js"));
            reglas.Add(new Regla("R04", new List<Condicion> { new Condicion("tipo_frontend", "SPA"), new Condicion("lenguajes_conocidos", "JavaScript") }, "framework_frontend", "React", 7, "SPA con JavaScript usa React", "Documentación oficial de React"));
            reglas.Add(new Regla("R05", new List<Condicion> { new Condicion("tipo_frontend", "SSR"), new Condicion("publico_objetivo", "global") }, "hosting_frontend", "Vercel", 7, "SSR global usa Vercel", "Documentación de Vercel"));

            // =====================================================================
            // BLOQUE 2: REGLAS DE BACKEND Y COMUNICACIÓN (R06 - R09)
            // =====================================================================
            // R06: SaaS/API complejos -> API REST
            reglas.Add(new Regla("R06", new List<Condicion> { new Condicion("tipo_proyecto", "SaaS"), new Condicion("complejidad", "alta") }, "tipo_backend", "API REST", 8, "Proyectos complejos SaaS/API usan API REST", "Martin Fowler"));
            reglas.Add(new Regla("R06b", new List<Condicion> { new Condicion("tipo_proyecto", "API"), new Condicion("complejidad", "alta") }, "tipo_backend", "API REST", 8, "Proyectos complejos SaaS/API usan API REST", "Martin Fowler"));

            // R07 - R08: Frameworks Backend
            reglas.Add(new Regla("R07", new List<Condicion> { new Condicion("tipo_backend", "API REST"), new Condicion("lenguajes_conocidos", "Python") }, "framework_backend", "FastAPI", 9, "API REST con Python usa FastAPI", "Documentación oficial de FastAPI"));
            reglas.Add(new Regla("R08", new List<Condicion> { new Condicion("tipo_backend", "API REST"), new Condicion("lenguajes_conocidos", "JavaScript") }, "framework_backend", "NestJS", 7, "API REST con JavaScript usa NestJS", "Documentación oficial de NestJS"));

            // R09: Tiempo real -> WebSockets
            reglas.Add(new Regla("R09", new List<Condicion> { new Condicion("necesita_tiempo_real", "sí"), new Condicion("tipo_backend", "API REST") }, "comunicacion", "WebSockets", 8, "Tiempo real con API REST usa WebSockets", "Documentación de WebSockets"));

            // =====================================================================
            // BLOQUE 3: BASES DE DATOS (R10 - R13)
            // =====================================================================
            // R10: Datos estructurados -> Relacional
            reglas.Add(new Regla("R10", new List<Condicion> { new Condicion("tipo_datos", "estructurado") }, "tipo_bd", "relacional", 9, "Datos estructurados usan BD relacional", "Kleppmann"));
            reglas.Add(new Regla("R10b", new List<Condicion> { new Condicion("tipo_datos", "mixto") }, "tipo_bd", "relacional", 9, "Datos mixtos usan BD relacional", "Kleppmann"));

            // R11: Datos no estructurados -> Documental
            reglas.Add(new Regla("R11", new List<Condicion> { new Condicion("tipo_datos", "no estructurado") }, "tipo_bd", "documental", 8, "Datos no estructurados usan BD documental", "MongoDB Guide"));
            reglas.Add(new Regla("R11b", new List<Condicion> { new Condicion("tipo_datos", "semiestructurado") }, "tipo_bd", "documental", 8, "Datos semiestructurados usan BD documental", "MongoDB Guide"));

            // R12 - R13: Motores de BD
            reglas.Add(new Regla("R12", new List<Condicion> { new Condicion("tipo_bd", "relacional"), new Condicion("escalabilidad_esperada", "alta") }, "motor_bd", "PostgreSQL", 9, "BD relacional escalable usa PostgreSQL", "Benchmark 2024"));
            reglas.Add(new Regla("R13", new List<Condicion> { new Condicion("tipo_bd", "documental"), new Condicion("necesita_ia", "sí") }, "motor_bd", "MongoDB", 8, "BD documental con IA usa MongoDB", "MongoDB Guide"));

            // =====================================================================
            // BLOQUE 4: HOSTING Y ARQUITECTURA (R14 - R18)
            // =====================================================================
            reglas.Add(new Regla("R14", new List<Condicion> { new Condicion("presupuesto", "bajo"), new Condicion("escalabilidad_esperada", "baja") }, "tipo_hosting", "serverless", 8, "Bajo presupuesto y baja escalabilidad usan serverless", "AWS Guide"));
            reglas.Add(new Regla("R15", new List<Condicion> { new Condicion("presupuesto", "alto"), new Condicion("escalabilidad_esperada", "alta") }, "tipo_hosting", "contenedores", 8, "Alto presupuesto y alta escalabilidad usan contenedores", "Docker Docs"));
            reglas.Add(new Regla("R16", new List<Condicion> { new Condicion("necesita_pagos", "sí"), new Condicion("publico_objetivo", "global") }, "proveedor_hosting", "Stripe + Vercel", 7, "Pagos globales usan Stripe + Vercel", "Stripe Docs"));

            // R17 - R18: Arquitectura
            reglas.Add(new Regla("R17", new List<Condicion> { new Condicion("tamano_equipo", "1 persona"), new Condicion("complejidad", "baja") }, "tipo_arquitectura", "monolito", 8, "Equipo pequeño y baja complejidad usan monolito", "Martin Fowler"));
            reglas.Add(new Regla("R17b", new List<Condicion> { new Condicion("tamano_equipo", "2-3"), new Condicion("complejidad", "media") }, "tipo_arquitectura", "monolito", 8, "Equipo pequeño usan monolito", "Martin Fowler"));
            reglas.Add(new Regla("R18", new List<Condicion> { new Condicion("tamano_equipo", "más de 6"), new Condicion("complejidad", "alta") }, "tipo_arquitectura", "microservicios", 7, "Equipo grande y alta complejidad usan microservicios", "Martin Fowler"));

            // =====================================================================
            // BLOQUE 5: REGLAS DE RESPALDO (FALLBACK) PARA EVITAR "NO DEFINIDO"
            // =====================================================================

            // --- Frontend por Defecto ---
            reglas.Add(new Regla("F01", new List<Condicion> { new Condicion("tipo_proyecto", "e-commerce") }, "framework_frontend", "Next.js", 1, "E-commerce recomienda Next.js", "Respaldo"));
            reglas.Add(new Regla("F02", new List<Condicion> { new Condicion("tipo_proyecto", "blog") }, "framework_frontend", "Next.js", 1, "Blog recomienda Next.js", "Respaldo"));
            reglas.Add(new Regla("F03", new List<Condicion> { new Condicion("tipo_proyecto", "landing") }, "framework_frontend", "Astro", 1, "Landing recomienda Astro", "Respaldo"));
            reglas.Add(new Regla("F04", new List<Condicion> { new Condicion("tipo_proyecto", "dashboard") }, "framework_frontend", "React", 1, "Dashboard recomienda React", "Respaldo"));
            reglas.Add(new Regla("F05", new List<Condicion> { new Condicion("tipo_proyecto", "red social") }, "framework_frontend", "React", 1, "Red social recomienda React", "Respaldo"));
            reglas.Add(new Regla("F06", new List<Condicion> { new Condicion("tipo_proyecto", "SaaS") }, "framework_frontend", "React", 1, "SaaS recomienda React", "Respaldo"));
            reglas.Add(new Regla("F07", new List<Condicion> { new Condicion("tipo_proyecto", "API") }, "framework_frontend", "Vue.js", 1, "APIs recomiendan Vue.js", "Respaldo"));

            // Frontend genérico (si no hay tipo de proyecto)
            reglas.Add(new Regla("F08", new List<Condicion> { new Condicion("lenguajes_conocidos", "JavaScript") }, "framework_frontend", "React", 1, "Por defecto, JS usa React", "Respaldo"));
            reglas.Add(new Regla("F09", new List<Condicion> { new Condicion("presupuesto", "bajo") }, "framework_frontend", "Svelte", 1, "Bajo presupuesto, Svelte es ligero", "Respaldo"));

            // --- Backend por Defecto ---
            reglas.Add(new Regla("B01", new List<Condicion> { new Condicion("lenguajes_conocidos", "Python") }, "framework_backend", "Django", 1, "Python usa Django", "Respaldo"));
            reglas.Add(new Regla("B02", new List<Condicion> { new Condicion("lenguajes_conocidos", "JavaScript") }, "framework_backend", "Express.js", 1, "JS usa Express", "Respaldo"));
            reglas.Add(new Regla("B03", new List<Condicion> { new Condicion("lenguajes_conocidos", "PHP") }, "framework_backend", "Laravel", 1, "PHP usa Laravel", "Respaldo"));
            reglas.Add(new Regla("B04", new List<Condicion> { new Condicion("lenguajes_conocidos", "Java") }, "framework_backend", "Spring Boot", 1, "Java usa Spring", "Respaldo"));
            reglas.Add(new Regla("B05", new List<Condicion> { new Condicion("lenguajes_conocidos", "C#") }, "framework_backend", "ASP.NET Core", 1, "C# usa ASP.NET", "Respaldo"));
            reglas.Add(new Regla("B06", new List<Condicion> { new Condicion("tipo_proyecto", "SaaS") }, "framework_backend", "Node.js", 1, "SaaS sugiere Node.js", "Respaldo"));

            // Backend genérico
            reglas.Add(new Regla("B07", new List<Condicion> { new Condicion("experiencia_equipo", "junior") }, "framework_backend", "Express.js", 1, "Juniors usan Express", "Respaldo"));
            reglas.Add(new Regla("B08", new List<Condicion> { new Condicion("experiencia_equipo", "senior") }, "framework_backend", "NestJS", 1, "Seniors usan NestJS", "Respaldo"));

            // --- Base de Datos por Defecto ---
            reglas.Add(new Regla("D01", new List<Condicion> { new Condicion("tipo_datos", "estructurado") }, "tipo_bd", "relacional", 1, "Estructurado -> Relacional", "Respaldo"));
            reglas.Add(new Regla("D02", new List<Condicion> { new Condicion("tipo_datos", "semiestructurado") }, "tipo_bd", "documental", 1, "Semiestructurado -> Documental", "Respaldo"));
            reglas.Add(new Regla("D03", new List<Condicion> { new Condicion("tipo_datos", "no estructurado") }, "tipo_bd", "documental", 1, "No estructurado -> Documental", "Respaldo"));
            reglas.Add(new Regla("D04", new List<Condicion> { new Condicion("tipo_datos", "mixto") }, "tipo_bd", "relacional", 1, "Mixto -> Relacional", "Respaldo"));

            // Motores por Defecto (si hay tipo_bd)
            reglas.Add(new Regla("D05", new List<Condicion> { new Condicion("tipo_bd", "relacional") }, "motor_bd", "MySQL", 1, "Relacional -> MySQL", "Respaldo"));
            reglas.Add(new Regla("D06", new List<Condicion> { new Condicion("tipo_bd", "documental") }, "motor_bd", "MongoDB", 1, "Documental -> MongoDB", "Respaldo"));

            // --- Hosting por Defecto ---
            reglas.Add(new Regla("H01", new List<Condicion> { new Condicion("presupuesto", "bajo") }, "tipo_hosting", "serverless", 1, "Bajo presupuesto -> Serverless", "Respaldo"));
            reglas.Add(new Regla("H02", new List<Condicion> { new Condicion("presupuesto", "medio") }, "tipo_hosting", "PaaS", 1, "Medio presupuesto -> PaaS", "Respaldo"));
            reglas.Add(new Regla("H03", new List<Condicion> { new Condicion("presupuesto", "alto") }, "tipo_hosting", "VPS", 1, "Alto presupuesto -> VPS", "Respaldo"));
            reglas.Add(new Regla("H04", new List<Condicion> { new Condicion("publico_objetivo", "global") }, "tipo_hosting", "CDN + Cloud", 1, "Global -> CDN", "Respaldo"));

            // --- Arquitectura por Defecto ---
            reglas.Add(new Regla("A01", new List<Condicion> { new Condicion("tamano_equipo", "1 persona") }, "tipo_arquitectura", "monolito", 1, "1 persona -> Monolito", "Respaldo"));
            reglas.Add(new Regla("A02", new List<Condicion> { new Condicion("tamano_equipo", "2-3") }, "tipo_arquitectura", "monolito", 1, "2-3 personas -> Monolito", "Respaldo"));
            reglas.Add(new Regla("A03", new List<Condicion> { new Condicion("tamano_equipo", "4-6") }, "tipo_arquitectura", "monolito modular", 1, "4-6 personas -> Monolito modular", "Respaldo"));
            reglas.Add(new Regla("A04", new List<Condicion> { new Condicion("tamano_equipo", "más de 6") }, "tipo_arquitectura", "microservicios", 1, "Más de 6 -> Microservicios", "Respaldo"));

            // --- Rellenos Específicos ---
            reglas.Add(new Regla("X01", new List<Condicion> { new Condicion("necesita_pagos", "sí") }, "proveedor_hosting", "Stripe", 1, "Pagos -> Stripe", "Respaldo"));
            reglas.Add(new Regla("X02", new List<Condicion> { new Condicion("necesita_tiempo_real", "sí") }, "comunicacion", "WebSockets", 1, "Tiempo real -> WebSockets", "Respaldo"));
            reglas.Add(new Regla("X03", new List<Condicion> { new Condicion("necesita_ia", "sí") }, "extra_ia", "Python / TensorFlow", 1, "IA -> TensorFlow", "Respaldo"));

            // --- Respaldos de Tipo (para que las tarjetas no queden vacías) ---
            reglas.Add(new Regla("T01", new List<Condicion> { new Condicion("necesita_seo", "sí") }, "tipo_frontend", "SSR", 1, "Por defecto, con SEO es SSR", "Respaldo"));
            reglas.Add(new Regla("T02", new List<Condicion> { new Condicion("necesita_seo", "no") }, "tipo_frontend", "SPA", 1, "Por defecto, sin SEO es SPA", "Respaldo"));
            reglas.Add(new Regla("T03", new List<Condicion> { new Condicion("complejidad", "baja") }, "tipo_backend", "API REST", 1, "Por defecto, baja complejidad es API REST", "Respaldo"));
            reglas.Add(new Regla("T04", new List<Condicion> { new Condicion("complejidad", "alta") }, "tipo_backend", "Monolito", 1, "Por defecto, alta complejidad es Monolito", "Respaldo"));

            // Regla para la confianza si no se llenó todo
            reglas.Add(new Regla("T05", new List<Condicion> { new Condicion("tipo_proyecto", "blog") }, "nivel_confianza", "medio", 1, "Confianza media por respaldo", "Respaldo"));
            
            // =====================================================================
            // BLOQUE 6: REGLAS DE INTEGRACIÓN FINAL (R19 y R20)
            // =====================================================================
            reglas.Add(new Regla("R19", new List<Condicion> { new Condicion("framework_frontend", "Next.js"), new Condicion("framework_backend", "FastAPI") }, "stack_recomendado", "completo", 10, "Construir stack completo", "Integración"));
            reglas.Add(new Regla("R20", new List<Condicion> { new Condicion("stack_recomendado", "completo") }, "nivel_confianza", "alto", 6, "Confianza alta", "Integración"));

            return reglas;
        }
    }
}