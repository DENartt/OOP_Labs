using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab2Sem1
{
    internal class MemoryGame
    {
        private const double Hidden = 0;
        private const double Revealed = 1;
        public MyMatrix CardValues { get; }
        public MyMatrix CardStates { get; }
        public int Moves { get; private set; }
        public int MatchedPairs { get; private set; }
        public int TotalPairs
        {
            get
            {
                return (CardValues.Height * CardValues.Width) / 2;
            }
        }
        public bool IsFinished
        {
            get
            {
                return MatchedPairs >= TotalPairs;
            }
        }
        public MemoryGame(int rows, int cols)
        {
            if (rows <= 0 || cols <= 0 || (rows * cols) % 2 != 0) 
                throw new ArgumentException("Board dimensions must be positive and contain an even number of cells");

            CardStates = new MyMatrix(new double[rows, cols]);
            CardValues = CreateShuffledMatrix(rows, cols);
        }
        public bool IsRevealed(int row, int col) 
        {
            return Math.Abs(CardStates[row, col] - Revealed) < 1e-9;
        } 

        public void Reveal(int row, int col)
        {
            CardStates[row, col] = Revealed;
        }

        public void Hide(int row, int col)
        {
            CardStates[row, col] = Hidden;
        }
        public bool TryMatch(int r1, int c1, int r2, int c2)
        {
            Moves++;
            if (Math.Abs(CardValues[r1, c1] - CardValues[r2, c2]) < 1e-9)
            {
                MatchedPairs++;
                return true;
            }

            return false;
        }
        private static MyMatrix CreateShuffledMatrix(int rows, int cols)
        {
            int totalCells = rows * cols;
            int pairCount = totalCells / 2;
            List<double> deck = new List<double>(totalCells);

            for (int value = 1; value <= pairCount; value++)
            {
                deck.Add(value);
                deck.Add(value);
            }

            Random rng = new Random();

            for (int i = deck.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (deck[i], deck[j]) = (deck[j], deck[i]);
            }

            double[,] data = new double[rows, cols];
            int idx = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    data[i, j] = deck[idx++];
                }
            }

            return new MyMatrix(data);
        }
    }
}