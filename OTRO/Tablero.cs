using System;
using System.Collections.Generic;

namespace OTRO
{
    public class Tablero
    {
        public int Tamaño { get; } = 3; // 3x3 cuadros (3 filas x 3 columnas de cuadros)
        public int PuntosJugador { get; private set; } = 0;
        public int PuntosIA { get; private set; } = 0;

        // Lógica: horizontales[y, x] - y = 0..Tamaño (filas de nodos), x = 0..Tamaño-1 (segmentos)
        // verticales[y, x] - y = 0..Tamaño-1, x = 0..Tamaño (columnas de nodos)
        private bool[,] horizontales;
        private bool[,] verticales;
        private char[,] cuadros; // '\0' vacío, 'J' jugador, 'I' ia

        // Plantilla ROMBO fija (no se modifica). La usamos como base para mostrar.
        private readonly string[] plantillaBase = new[]
        {
            "        +---+        ",
            "        |   |        ",
            "    +---+   +---+    ",
            "    |           |    ",
            "+---+           +---+",
            "|                   |",
            "+---+           +---+",
            "    |           |    ",
            "    +---+   +---+    ",
            "        |   |        ",
            "        +---+        "
        };

        // Mapeo de nodos lógicos (0..Tamaño) a posiciones en la plantilla (filas, cols)
        private readonly int[] pointRows = new int[] { 2, 4, 6, 8 };   // y -> fila física (plantilla)
        private readonly int[] pointCols = new int[] { 4, 8, 12, 16 }; // x -> columna física (plantilla)

        public Tablero()
        {
            horizontales = new bool[Tamaño + 1, Tamaño];
            verticales = new bool[Tamaño, Tamaño + 1];
            cuadros = new char[Tamaño, Tamaño];

            // Inicializa marcados en la lógica según lo que ya exista en la plantilla
            InicializarDesdePlantilla();
        }

        // Detecta en la plantilla qué segmentos ya existen (contorno) y los marca en arrays.
        private void InicializarDesdePlantilla()
        {
            // Copiamos la plantilla en un arreglo de chars temporal
            var fig = new List<char[]>();
            foreach (var line in plantillaBase) fig.Add(line.ToCharArray());

            // Para cada segmento lógico comprobamos si en la plantilla hay '-' o '|' y lo marcamos
            for (int y = 0; y <= Tamaño; y++)
            {
                for (int x = 0; x < Tamaño; x++)
                {
                    // horizontal entre (x,y) - (x+1,y)
                    int fila = pointRows[y];
                    int colStart = pointCols[x] + 1; // tres guiones ocupan colStart..colStart+2
                    if (fila >= 0 && fila < fig.Count && colStart + 2 < fig[0].Length)
                    {
                        if (fig[fila][colStart] == '-' || fig[fila][colStart + 1] == '-' || fig[fila][colStart + 2] == '-')
                            horizontales[y, x] = true;
                    }
                }
            }

            for (int y = 0; y < Tamaño; y++)
            {
                for (int x = 0; x <= Tamaño; x++)
                {
                    // vertical entre (x,y) - (x,y+1)
                    int col = pointCols[x];
                    int rowMiddle = pointRows[y] + 1; // the '|' is typically in the middle row between nodes
                    if (rowMiddle >= 0 && rowMiddle < fig.Count && col >= 0 && col < fig[0].Length)
                    {
                        if (fig[rowMiddle][col] == '|')
                            verticales[y, x] = true;
                    }
                }
            }

            // cuadros queda vacío por defecto; puntos iniciales 0
        }

        // Lista de movimientos posibles (segmentos que NO están marcados)
        public List<Linea> MovimientosPosibles()
        {
            var movs = new List<Linea>();

            for (int y = 0; y <= Tamaño; y++)
                for (int x = 0; x < Tamaño; x++)
                    if (!horizontales[y, x])
                        movs.Add(new Linea(x, y, x + 1, y));

            for (int y = 0; y < Tamaño; y++)
                for (int x = 0; x <= Tamaño; x++)
                    if (!verticales[y, x])
                        movs.Add(new Linea(x, y, x, y + 1));

            return movs;
        }

        // Marca una línea; devuelve ResultadoMovimiento con MovimientoValido y GanoPunto.
        public ResultadoMovimiento MarcarLinea(Linea l, bool esIA)
        {
            var res = new ResultadoMovimiento { MovimientoValido = false, GanoPunto = false };

            // Validar movimiento adyacente
            if (!EsAdyacenteValida(l)) return res;

            if (l.Y1 == l.Y2)
            {
                int y = l.Y1;
                int x = Math.Min(l.X1, l.X2);
                if (y < 0 || y > Tamaño || x < 0 || x >= Tamaño) return res;
                if (horizontales[y, x]) return res; // ya marcada

                horizontales[y, x] = true;
                res.MovimientoValido = true;
            }
            else if (l.X1 == l.X2)
            {
                int x = l.X1;
                int y = Math.Min(l.Y1, l.Y2);
                if (x < 0 || x > Tamaño || y < 0 || y >= Tamaño) return res;
                if (verticales[y, x]) return res;

                verticales[y, x] = true;
                res.MovimientoValido = true;
            }
            else
            {
                // no es ortogonal
                return res;
            }

            // Verificar si con ese movimiento se completaron cuadros
            bool gano = VerificarCuadros(esIA);
            res.GanoPunto = gano;
            return res;
        }

        // Verificar y asignar cuadros completados; retorna true si ganó al menos uno
        private bool VerificarCuadros(bool esIA)
        {
            bool any = false;
            for (int y = 0; y < Tamaño; y++)
            {
                for (int x = 0; x < Tamaño; x++)
                {
                    if (cuadros[y, x] == '\0' &&
                        horizontales[y, x] && horizontales[y + 1, x] &&
                        verticales[y, x] && verticales[y, x + 1])
                    {
                        cuadros[y, x] = esIA ? 'I' : 'J';
                        if (esIA) PuntosIA++; else PuntosJugador++;
                        any = true;
                    }
                }
            }
            return any;
        }

        // Comprueba que la línea conecta puntos adyacentes "válidos" en la malla lógica
        private bool EsAdyacenteValida(Linea l)
        {
            int dx = Math.Abs(l.X1 - l.X2);
            int dy = Math.Abs(l.Y1 - l.Y2);
            if ((dx == 1 && dy == 0) || (dx == 0 && dy == 1))
                return true;
            return false;
        }

        // Copiar (clona las matrices y puntos) — usado por la IA
        public Tablero Copiar()
        {
            var t = (Tablero)this.MemberwiseClone();
            t.horizontales = (bool[,])this.horizontales.Clone();
            t.verticales = (bool[,])this.verticales.Clone();
            t.cuadros = (char[,])this.cuadros.Clone();
            // Puntos ya copiados por MemberwiseClone
            return t;
        }

        public bool JuegoTerminado()
        {
            // terminado si todos los cuadros tienen dueño (Tamaño*Tamaño cuadros)
            for (int y = 0; y < Tamaño; y++)
                for (int x = 0; x < Tamaño; x++)
                    if (cuadros[y, x] == '\0') return false;
            return true;
        }

        // Dibuja: plantilla fija + overlay de líneas marcadas y letras de cuadros
        public void Dibujar()
        {
            Console.WriteLine("=== 🍪 Juego de la Galleta ===\n");

            // crear copia en char[][] de la plantilla
            int filas = plantillaBase.Length;
            int cols = plantillaBase[0].Length;
            char[][] figura = new char[filas][];
            for (int i = 0; i < filas; i++)
                figura[i] = plantillaBase[i].ToCharArray();

            // overlay horizontales marcadas (incluye bordes que detectamos al inicio)
            for (int y = 0; y <= Tamaño; y++)
            {
                for (int x = 0; x < Tamaño; x++)
                {
                    if (horizontales[y, x])
                    {
                        int fila = pointRows[y];
                        int colStart = pointCols[x] + 1; // tres guiones
                        if (fila >= 0 && fila < filas && colStart + 2 < cols)
                        {
                            figura[fila][colStart] = '-';
                            figura[fila][colStart + 1] = '-';
                            figura[fila][colStart + 2] = '-';
                        }
                    }
                }
            }

            // overlay verticales marcadas (single '|' in middle between nodes)
            for (int y = 0; y < Tamaño; y++)
            {
                for (int x = 0; x <= Tamaño; x++)
                {
                    if (verticales[y, x])
                    {
                        int col = pointCols[x];
                        int rowMiddle = pointRows[y] + 1; // row between node rows
                        if (rowMiddle >= 0 && rowMiddle < filas && col >= 0 && col < cols)
                        {
                            figura[rowMiddle][col] = '|';
                        }
                    }
                }
            }

            // overlay cuadros completados (J/I): mapear cuadro (y,x) a centro en figura
            for (int y = 0; y < Tamaño; y++)
            {
                for (int x = 0; x < Tamaño; x++)
                {
                    char c = cuadros[y, x];
                    if (c != '\0')
                    {
                        // centro posición aproximada entre node positions:
                        int filaCentro = (pointRows[y] + pointRows[y + 1 < pointRows.Length ? y + 1 : y]) / 2;
                        int colCentro = (pointCols[x] + pointCols[x + 1 < pointCols.Length ? x + 1 : x]) / 2;
                        if (filaCentro >= 0 && filaCentro < filas && colCentro >= 0 && colCentro < cols)
                        {
                            figura[filaCentro][colCentro] = c;
                        }
                    }
                }
            }

            // imprimir
            for (int i = 0; i < filas; i++)
            {
                Console.WriteLine(new string(figura[i]));
            }

            Console.WriteLine($"\nPuntos Jugador: {PuntosJugador} | Puntos IA: {PuntosIA}");
        }

        public void MostrarAyudaDeCoordenadas()
        {
            Console.WriteLine("\n=== 📍 MAPA DE COORDENADAS ===\n");

            for (int y = 0; y <= Tamaño; y++)
            {
                // Mostrar coordenadas de puntos
                for (int x = 0; x <= Tamaño; x++)
                {
                    Console.Write($"({x},{y})  ");
                }
                Console.WriteLine();

                // Mostrar líneas intermedias para claridad visual
                if (y < Tamaño)
                {
                    for (int x = 0; x <= Tamaño; x++)
                    {
                        if (x < Tamaño)
                            Console.Write("   |      ");
                    }
                    Console.WriteLine();
                }
            }

            Console.WriteLine("\nPuedes conectar puntos adyacentes:");
            Console.WriteLine("👉 Ejemplo horizontal:  0 0 1 0");
            Console.WriteLine("👉 Ejemplo vertical:    1 0 1 1");
            Console.WriteLine("(Introduce 'q' para salir del juego)\n");
        }

    }
}
