using System;
using System.Threading;

namespace OTRO
{
    class Program
    {
        static void Main()
        {
            Console.Title = "Juego de la Galleta - ROMBO (IA)";
            var tablero = new Tablero();
            var ia = new IA();

            Console.WriteLine("=== 🍪 Juego de la Galleta ===");
            Console.WriteLine("Reglas resumidas:");
            Console.WriteLine("- La figura ROMBO es fija (no cambia la plantilla ASCII).");
            Console.WriteLine("- Juegas marcando líneas entre puntos lógicos (0..3).");
            Console.WriteLine("- Entrada: x1 y1 x2 y2  (ejemplo: 1 0 2 0 -> horizontal entre (1,0)-(2,0))");
            Console.WriteLine("- Si completas un cuadro (aunque use el borde), ganas punto y repites turno.\n");
            Console.WriteLine("Pulsa Enter para comenzar...");
            Console.ReadLine();

            while (!tablero.JuegoTerminado())
            {
                Console.Clear();
                tablero.MostrarAyudaDeCoordenadas();
                tablero.Dibujar();

                Console.WriteLine("\nTu turno: ingresa x1 y1 x2 y2 (puntos 0..3) o 'q' para salir:");
                Console.Write(">>> ");
                string entrada = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(entrada)) continue;
                if (entrada.ToLower() == "q") break;

                var partes = entrada.Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
                if (partes.Length != 4)
                {
                    Console.WriteLine("Formato inválido. Usa: x1 y1 x2 y2 (ejemplo: 1 1 2 1)");
                    Thread.Sleep(900);
                    continue;
                }

                if (!int.TryParse(partes[0], out int x1) ||
                    !int.TryParse(partes[1], out int y1) ||
                    !int.TryParse(partes[2], out int x2) ||
                    !int.TryParse(partes[3], out int y2))
                {
                    Console.WriteLine("Coordenadas no válidas (deben ser enteros).");
                    Thread.Sleep(900);
                    continue;
                }

                var linea = new Linea(x1, y1, x2, y2);
                var resultado = tablero.MarcarLinea(linea, false);

                if (!resultado.MovimientoValido)
                {
                    Console.WriteLine("Movimiento inválido (no adyacente o ya marcado). Intenta otra vez.");
                    Thread.Sleep(900);
                    continue;
                }

                // Si el jugador gana punto, repite turno
                if (resultado.GanoPunto)
                {
                    Console.WriteLine("¡Cerraste un cuadro! 🎉 Repites turno.");
                    Thread.Sleep(900);
                    continue;
                }

                // Turno IA
                Console.WriteLine("Turno IA...");
                Thread.Sleep(800);
                var movIA = ia.ElegirMovimiento(tablero);
                if (movIA != null)
                {
                    var resIA = tablero.MarcarLinea(movIA, true);
                    Console.WriteLine($"🤖 IA marcó: {movIA}");
                    Thread.Sleep(900);

                    // IA repite solo una vez máximo por turno (equilibrado)
                    if (resIA.GanoPunto && !tablero.JuegoTerminado())
                    {
                        tablero.Dibujar();
                        Console.WriteLine("IA cerró un cuadro. Le toca otra vez...");
                        Thread.Sleep(800);
                        var movExtra = ia.ElegirMovimiento(tablero);
                        if (movExtra != null)
                        {
                            tablero.MarcarLinea(movExtra, true);
                            Console.WriteLine($"IA marcó: {movExtra}");
                            Thread.Sleep(800);
                        }
                    }
                }
            }

            // Fin del juego
            Console.Clear();
            tablero.Dibujar();
            Console.WriteLine("\n=== FIN DEL JUEGO ===");
            Console.WriteLine($"Puntos final -> Jugador: {tablero.PuntosJugador} | IA: {tablero.PuntosIA}");
            if (tablero.PuntosJugador > tablero.PuntosIA) Console.WriteLine("🎉 ¡Ganaste!");
            else if (tablero.PuntosJugador < tablero.PuntosIA) Console.WriteLine("🤖 La IA ganó.");
            else Console.WriteLine("🤝 Empate.");
            Console.WriteLine("Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
