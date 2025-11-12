using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoGalleta
{
    public class GameState
    {
        public bool[,] Board { get; private set; }
        public int Rows { get; }
        public int Cols { get; }

        public GameState(int rows, int cols)
        {
            Rows = rows;
            Cols = cols;
            Board = new bool[rows, cols];

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    Board[i, j] = true;
        }

        private GameState(bool[,] board, int rows, int cols)
        {
            Rows = rows;
            Cols = cols;
            Board = board;
        }

        public GameState MakeMove(int r, int c)
        {
            if (!Board[r, c]) return this;

            bool[,] newBoard = (bool[,])Board.Clone();

            for (int i = r; i < Rows; i++)
                for (int j = c; j < Cols; j++)
                    newBoard[i, j] = false;

            return new GameState(newBoard, Rows, Cols);
        }

        public bool IsGameOver()
        {
            // Termina si solo queda viva la galleta (0,0)
            int restantes = 0;
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                    if (Board[i, j]) restantes++;

            return restantes == 1 && Board[0, 0];
        }

        public List<(int r, int c)> GetValidMoves()
        {
            List<(int r, int c)> moves = new List<(int r, int c)>();
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                    if (Board[i, j])
                        moves.Add((i, j));

            return moves;
        }

        public override bool Equals(object obj)
        {
            if (obj is not GameState other) return false;
            if (Rows != other.Rows || Cols != other.Cols) return false;

            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                    if (Board[i, j] != other.Board[i, j]) return false;

            return true;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                for (int i = 0; i < Rows; i++)
                    for (int j = 0; j < Cols; j++)
                        if (Board[i, j])
                            hash = hash * 31 + (i * Rows + j).GetHashCode();
                return hash;
            }
        }

        public void PrintBoard()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Estado actual de la galleta:\n");

            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                    Console.Write(Board[i, j] ? "🍪 " : "  ");
                Console.WriteLine();
            }

            Console.ResetColor();
        }
    }
}
