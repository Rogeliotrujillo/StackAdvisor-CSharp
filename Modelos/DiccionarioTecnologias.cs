using System.Collections.Generic;

namespace StackAdvisor.Modelos
{
    public static class DiccionarioTecnologias
    {
        public static Dictionary<string, string> ObtenerDefiniciones()
        {
            return new Dictionary<string, string>
            {
                // --- Frontend ---
                { "SSR", "Renderizado del lado del servidor (Server-Side Rendering). Mejora drásticamente el SEO y la velocidad de carga inicial." },
                { "SPA", "Aplicación de una sola página (Single Page Application). Carga una sola vez y actualiza el contenido dinámicamente sin recargar." },
                { "React", "Librería de JavaScript para construir interfaces de usuario interactivas basadas en componentes reutilizables." },
                { "Next.js", "Framework de React que permite renderizado en el servidor (SSR) y generación de sitios estáticos." },
                { "Svelte", "Compilador de frontend que convierte el código en JavaScript puro, resultando en aplicaciones muy rápidas y ligeras." },
                { "Astro", "Framework enfocado en contenido, ideal para blogs y landings, enviando cero JavaScript al cliente por defecto." },
                { "Vue.js", "Framework progresivo de JavaScript, fácil de aprender y muy usado para interfaces de usuario." },
                
                // --- Backend ---
                { "API REST", "Estilo de arquitectura de software basado en HTTP para la comunicación ligera entre sistemas." },
                { "Monolito", "Arquitectura donde toda la aplicación se ejecuta y despliega como un solo proceso o servidor." },
                { "FastAPI", "Framework moderno de Python para construir APIs RESTful de alto rendimiento y rápida curva de aprendizaje." },
                { "NestJS", "Framework de Node.js progresivo, escrito en TypeScript, ideal para arquitecturas empresariales escalables." },
                { "Express.js", "Framework minimalista de Node.js, el estándar para crear APIs rápidas y flexibles." },
                { "Django", "Framework de Python con 'baterías incluidas', ideal para desarrollo rápido y seguro." },
                { "Laravel", "Framework de PHP elegante y potente, con excelente gestión de bases de datos y seguridad." },
                { "Spring Boot", "Framework de Java para crear microservicios y aplicaciones empresariales robustas." },
                { "ASP.NET Core", "Framework de Microsoft multiplataforma y de alto rendimiento para construir aplicaciones web modernas." },

                // --- Base de datos ---
                { "relacional", "Modelo de base de datos que organiza la información en tablas con filas y columnas estrictas." },
                { "documental", "Modelo de base de datos NoSQL que guarda la información en documentos tipo JSON flexibles." },
                { "PostgreSQL", "Base de datos relacional de código abierto avanzada, muy robusta, segura y escalable." },
                { "MySQL", "Sistema de gestión de bases de datos relacional, el más popular del mundo para aplicaciones web." },
                { "MongoDB", "Base de datos NoSQL orientada a documentos, ideal para datos no estructurados y escalabilidad horizontal." },

                // --- Hosting ---
                { "serverless", "Modelo en la nube donde no gestionas servidores; pagas solo por el tiempo exacto de ejecución del código." },
                { "PaaS", "Plataforma como Servicio. El proveedor gestiona la infraestructura y tú solo subes tu código." },
                { "VPS", "Servidor Privado Virtual. Una máquina virtual dedicada con control total sobre el sistema operativo." },
                { "contenedores", "Tecnología (como Docker) que empaqueta una aplicación y sus dependencias para ejecutarse en cualquier lugar." },
                { "Vercel", "Plataforma en la nube especializada en el despliegue de aplicaciones frontend." },
                { "Stripe", "Pasarela de pago líder para procesar transacciones en línea de forma segura y global." }
            };
        }
    }
}