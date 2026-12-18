using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2Sem1
{
    internal class ConsoleMemorySession
    {
        public void Run()
        {
            Console.WriteLine("Enter number of rows: ");
            int rows = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter number of cols: ");
            int cols = int.Parse(Console.ReadLine());

            MemoryGame game = new MemoryGame(rows, cols);

            while (!game.IsFinished)
            {
                Render(game, "Select the first card (row col):");
                if (!TryReadCard(game, out int r1, out int c1, null, null))
                {
                    continue;
                }

                game.Reveal(r1, c1);
                Render(game, "Select the second card (row col):");

                if (!TryReadCard(game, out int r2, out int c2, r1, c1))
                {
                    game.Hide(r1, c1);
                    continue;
                }

                game.Reveal(r2, c2);
                bool matched = game.TryMatch(r1, c1, r2, c2);

                Render(game, matched ? "Match found! Cards stay face up" : "No match. Flipping cards back");

                Thread.Sleep(matched ? 800 : 1400);

                if (!matched)
                {
                    game.Hide(r1, c1);
                    game.Hide(r2, c2);
                }
            }

            Render(game, $"Victory! All {game.TotalPairs} pairs found in {game.Moves} moves");
        }

        private void Render(MemoryGame game, string message)
        {
            Console.Clear();
            Console.WriteLine($"Moves: {game.Moves} | Pairs: {game.MatchedPairs}/{game.TotalPairs}\n");

            for (int i = 0; i < game.CardValues.Height; i++)
            {
                for (int j = 0; j < game.CardValues.Width; j++)
                {
                    Console.Write(game.IsRevealed(i, j) ? $"[{game.CardValues[i, j],2}] " : "[ * ] ");
                }
                Console.WriteLine();
            }

            Console.WriteLine($"\n{message}");
        }

        private bool TryReadCard(MemoryGame game, out int row, out int col, int? forbiddenRow, int? forbiddenCol)
        {
            row = -1; col = -1;

            string[] parts = Console.ReadLine().Split(' ');

            if (parts == null || parts.Length != 2 || !int.TryParse(parts[0], out int r) || !int.TryParse(parts[1], out int c))
            {
                ShowError("Invalid format. Enter two integers separated by space.");
                return false;
            }

            row = r - 1;
            col = c - 1;

            if (row < 0 || row >= game.CardValues.Height || col < 0 || col >= game.CardValues.Width)
            {
                ShowError("Coordinates are out of matrix bounds.");
                return false;
            }

            if (forbiddenRow == row && forbiddenCol == col)
            {
                ShowError("You cannot pick the same card twice in one turn.");
                return false;
            }

            if (game.IsRevealed(row, col))
            {
                ShowError("This card is already revealed.");
                return false;
            }

            return true;
        }

        private void ShowError(string text)
        {
            Console.WriteLine($"{text} Press Enter to continue");
            Console.ReadLine();
        }
    }
}