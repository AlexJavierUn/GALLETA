using System;
using System.Linq;
using System.Collections.Generic;

namespace OTRO
{
    public class IA
    {
        private const int PROFUNDIDAD = 4;

        public Linea ElegirMovimiento(Tablero tablero)
        {
            var posibles = tablero.MovimientosPosibles();
            if (posibles == null || posibles.Count == 0) return null;

            int mejorValor = int.MinValue;
            Linea mejor = posibles[0];

            foreach (var mov in posibles)
            {
                var copia = tablero.Copiar();
                var res = copia.MarcarLinea(mov, true);
                // Si gana punto, IA puede jugar otra vez — en minimax lo tratamos como esMax manteniéndolo
                int valor = Minimax(copia, PROFUNDIDAD - 1, false, int.MinValue, int.MaxValue);
                if (valor > mejorValor)
                {
                    mejorValor = valor;
                    mejor = mov;
                }
            }
            return mejor;
        }

        private int Minimax(Tablero t, int profundidad, bool esMax, int alfa, int beta)
        {
            if (profundidad == 0 || t.JuegoTerminado())
                return Evaluar(t);

            if (esMax)
            {
                int mejor = int.MinValue;
                foreach (var mov in t.MovimientosPosibles())
                {
                    var copia = t.Copiar();
                    copia.MarcarLinea(mov, true);
                    int val = Minimax(copia, profundidad - 1, false, alfa, beta);
                    mejor = Math.Max(mejor, val);
                    alfa = Math.Max(alfa, mejor);
                    if (beta <= alfa) break; // poda
                }
                return mejor;
            }
            else
            {
                int peor = int.MaxValue;
                foreach (var mov in t.MovimientosPosibles())
                {
                    var copia = t.Copiar();
                    copia.MarcarLinea(mov, false);
                    int val = Minimax(copia, profundidad - 1, true, alfa, beta);
                    peor = Math.Min(peor, val);
                    beta = Math.Min(beta, peor);
                    if (beta <= alfa) break;
                }
                return peor;
            }
        }

        private int Evaluar(Tablero t)
        {
            // heurística: IA gana puntos y además menor número de movimientos restantes es ligeramente mejor
            return (t.PuntosIA - t.PuntosJugador) * 100 - t.MovimientosPosibles().Count;
        }
    }
}
