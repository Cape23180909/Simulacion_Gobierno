using System;
using System.Threading;

class Program
{
    static string[] PARTIDOS = { "CONSERVADOR", "LIBERAL" };
    static string[] POLITICAS = { "PERMISIVA", "COERCITIVA" };
    static string[] CONTIENDAS = { "BAJA", "ALTA" };

    class Gobierno
    {
        public string partido;
        public string politica;
        public int años_en_poder;

        public Gobierno(string partido, string politica)
        {
            this.partido = partido;
            this.politica = politica;
            this.años_en_poder = 0;
        }
    }

    class Pueblo
    {
        public string contienda;

        public Pueblo(string contienda)
        {
            this.contienda = contienda;
        }
    }

    static void Simular(double retraso = 0.1)
    {
        Random random = new Random();

        // Gobierno inicial aleatorio
        Gobierno gobierno = new Gobierno(
            PARTIDOS[random.Next(PARTIDOS.Length)],
            POLITICAS[random.Next(POLITICAS.Length)]
        );

        // Pueblo inicial con contienda BAJA
        Pueblo pueblo = new Pueblo("BAJA");

        int año = 1;

        Console.WriteLine("=== SIMULACIÓN GOBIERNO-PUEBLO ===");
        Console.WriteLine($"Inicio: Gobierno {gobierno.partido} con política {gobierno.politica}");

        while (true)
        {
            Console.WriteLine($"\n--- Año {año} ---");
            Console.WriteLine($"Gobierno: {gobierno.partido}");
            Console.WriteLine($"Política: {gobierno.politica}");
            Console.WriteLine($"Contienda Civil: {pueblo.contienda}");
            Console.WriteLine($"Años en poder: {gobierno.años_en_poder}");

            // REGLA 1: La política determina la contienda del PRÓXIMO año
            string contienda_proximo_año = pueblo.contienda; // Por defecto se mantiene

            if (gobierno.politica == "COERCITIVA")
            {
                contienda_proximo_año = "ALTA";
                Console.WriteLine(" Política COERCITIVA → Contienda ALTA para el próximo año");
            }
            else if (gobierno.politica == "PERMISIVA")
            {
                contienda_proximo_año = "BAJA";
                Console.WriteLine(" Política PERMISIVA → Contienda BAJA para el próximo año");
            }

            // REGLA 2: Evaluar cambio de gobierno basado en la contienda ACTUAL
            bool cambio_gobierno = false;

            if (pueblo.contienda == "ALTA")
            {
                string nuevo_partido = gobierno.partido == "LIBERAL" ? "CONSERVADOR" : "LIBERAL";
                Console.WriteLine($" ¡Contienda ALTA! → Cambio de gobierno a {nuevo_partido}");

                // REGLA 4: Gobierno conservador mantiene la política del predecesor
                string politica_mantenida = gobierno.politica;

                gobierno = new Gobierno(nuevo_partido, politica_mantenida);
                gobierno.años_en_poder = 0; // Reiniciar contador
                cambio_gobierno = true;

                Console.WriteLine($" Nuevo gobierno {gobierno.partido} hereda política {gobierno.politica}");
            }
            else
            {
                // REGLA 3: Partido permanece si contienda es BAJA
                gobierno.años_en_poder++;
                Console.WriteLine($" Contienda BAJA → Gobierno se mantiene ({gobierno.años_en_poder} años en poder)");
            }

            // REGLA 4: Comportamiento según tipo de partido (solo después del primer año)
            if (!cambio_gobierno && año > 1)
            {
                if (gobierno.partido == "LIBERAL")
                {
                    // Gobierno liberal puede cambiar política
                    string nueva_politica = POLITICAS[random.Next(POLITICAS.Length)];
                    if (nueva_politica != gobierno.politica)
                    {
                        Console.WriteLine($" Gobierno LIBERAL cambia política de {gobierno.politica} a {nueva_politica}");
                        gobierno.politica = nueva_politica;
                    }
                }
                else if (gobierno.partido == "CONSERVADOR")
                {
                    // REGLA 4: Gobierno conservador NUNCA cambia su política
                    Console.WriteLine(" Gobierno CONSERVADOR mantiene política (no cambia)");
                }
            }

            // Avanzar al próximo año aplicando la contienda determinada
            pueblo.contienda = contienda_proximo_año;
            año++;

            // Condición de término opcional (para evitar loop infinito)
            if (año > 20)
            {
                Console.WriteLine("\n=== Fin de simulación (20 años) ===");
                break;
            }

            Thread.Sleep((int)(retraso * 1000));
        }
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Simulación de Gobierno-Pueblo");
        Console.WriteLine("Reglas:");
        Console.WriteLine("1. Política coercitiva → Contienda ALTA próximo año");
        Console.WriteLine("2. Política permisiva → Contienda BAJA próximo año");
        Console.WriteLine("3. Contienda ALTA → Cambio de gobierno");
        Console.WriteLine("4. Gobierno conservador NUNCA cambia política");
        Console.WriteLine("Presiona Enter para comenzar...");
        Console.ReadLine();

        Simular(retraso: 1.0);
    }
}