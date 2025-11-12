using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoGalleta
{
    public class AIPlayer
    {
        private Dictionary<GameState, int> memo = new();

        public (int r, int c) GetBestMove(GameState state)
        {
            int bestScore = int.MinValue;
            (int r, int c) bestMove = (0, 0);

            foreach (var move in state.GetValidMoves())
            {
                // Saltar el movimiento de la galleta envenenada (0,0) si hay otros disponibles
                if (move.r == 0 && move.c == 0 && state.GetValidMoves().Count > 1)
                    continue;

                GameState next = state.MakeMove(move.r, move.c);
                int score = -Minimax(next);

                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = move;
                }

                if (bestScore == 1) break; // poda
            }

            return bestMove;
        }

        private int Minimax(GameState state)
        {
            // Caso base: si el juego terminó (solo queda la galleta venenosa)
            if (state.IsGameOver()) return -1;

            if (memo.ContainsKey(state)) return memo[state];

            int best = int.MinValue;
            foreach (var move in state.GetValidMoves())
            {
                if (move.r == 0 && move.c == 0 && state.GetValidMoves().Count > 1)
                    continue;

                GameState next = state.MakeMove(move.r, move.c);
                int val = -Minimax(next);
                if (val > best) best = val;

                if (best == 1) break; // poda temprana
            }

            memo[state] = best;
            return best;
        }
    }
}
