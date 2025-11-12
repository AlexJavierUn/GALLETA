using JuegoGalleta;
using System;

namespace JuegoDeLaGalleta
{
    class Program
    {
        static void Main()
        {
            Console.Title = "🍪 Juego de la Galleta (CHOMP) - IA con Minimax";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Bienvenido al Juego de la Galleta ===");
            Console.WriteLine("Reglas:");
            Console.WriteLine("- Tablero de galletas 🍪 (la esquina [0,0] está envenenada).");
            Console.WriteLine("- Cada turno, elige una galleta. Se 'comen' todas las que están debajo y a la derecha.");
            Console.WriteLine("- Pierde quien come la galleta envenenada.\n");
            Console.ResetColor();

            Console.Write("Ingrese número de filas: ");
            int rows = int.Parse(Console.ReadLine() ?? "4");

            Console.Write("Ingrese número de columnas: ");
            int cols = int.Parse(Console.ReadLine() ?? "5");

            GameState state = new(rows, cols);
            AIPlayer ai = new();

            bool playerTurn = true;

            while (true)
            {
                state.PrintBoard();

                if (state.IsGameOver())
                {
                    if (playerTurn)
                        Console.WriteLine("\n💀 ¡Te comiste la galleta envenenada! Perdiste.");
                    else
                        Console.WriteLine("\n🎉 La IA se comió la galleta envenenada. ¡Ganaste!");
                    break;
                }

                if (playerTurn)
                {
                    Console.WriteLine("\nTu turno:");
                    Console.Write("Fila: ");
                    int r = int.Parse(Console.ReadLine() ?? "0");
                    Console.Write("Columna: ");
                    int c = int.Parse(Console.ReadLine() ?? "0");

                    if (r < 0 || r >= rows || c < 0 || c >= cols || !state.Board[r, c])
                    {
                        Console.WriteLine("Movimiento inválido. Intenta otra vez.");
                        continue;
                    }

                    state = state.MakeMove(r, c);
                }
                else
                {
                    Console.WriteLine("\nTurno de la IA...");
                    var move = ai.GetBestMove(state);
                    Console.WriteLine($"La IA elige la galleta en ({move.r}, {move.c})");
                    state = state.MakeMove(move.r, move.c);
                }

                playerTurn = !playerTurn;
            }

            Console.WriteLine("\nPresiona Enter para salir...");
            Console.ReadLine();
        }
    }
}
