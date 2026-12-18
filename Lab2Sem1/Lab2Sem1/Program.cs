namespace Lab2Sem1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Select an option:");
                Console.WriteLine("1 - Work with matrices");
                Console.WriteLine("2 - Play Memory game");
                Console.WriteLine("0 - Exit");

                int input = int.Parse(Console.ReadLine());

                switch (input)
                {
                    case 0:
                        Console.WriteLine("Exiting program");
                        return;
                    case 1:
                        WorkWithMatrices();
                        break;
                    case 2:
                        PlayMemoryGame();
                        break;
                    default:
                        Console.WriteLine("Unknown option. Please choose 1, 2, or 0");
                        break;
                }

                Console.WriteLine("\nPress Enter to return to the menu...");
                Console.ReadLine();
            }
        }
        static void PlayMemoryGame()
        {
            ConsoleMemorySession session = new ConsoleMemorySession();
            session.Run();
        }
        static void WorkWithMatrices()
        {
            try
            {
                Console.WriteLine("1. String constructor test:");
                string data = "1.5\t2.0\t3.1\n4.2\t5.5\t6.0";
                MyMatrix m1 = new MyMatrix(data);
                Console.WriteLine($"Height: {m1.Height}, Width: {m1.Width}");
                Console.WriteLine("Matrix m1:");
                Console.WriteLine(m1);

                Console.WriteLine("\n2. Indexers and getters test:");
                Console.WriteLine($"Element [0, 1] via indexer: {m1[0, 1]}");
                Console.WriteLine($"Element [1, 2] via getElement(): {m1.getElement(1, 2)}");

                m1[0, 1] = 99.9;
                Console.WriteLine("After setting m1[0, 1] = 99.9:");
                Console.WriteLine(m1);

                Console.WriteLine("\n3. Copy constructor test:");
                MyMatrix m2 = new MyMatrix(m1);
                Console.WriteLine("Matrix copy (m2):");
                Console.WriteLine(m2);

                Console.WriteLine("\n4. Addition operator (+) test:");
                string[] data2 = { "1 1 1", "1 1 1" };
                MyMatrix m3 = new MyMatrix(data2);
                MyMatrix mSum = m1 + m3;
                Console.WriteLine("Result of m1 + m3:");
                Console.WriteLine(mSum);

                Console.WriteLine("\n5. Multiplication operator (*) test:");
                MyMatrix a = new MyMatrix("5\t6\n7\t8\n5\t6");
                MyMatrix b = new MyMatrix("1\t2\n3\t4");
                MyMatrix mMul = a * b;
                Console.WriteLine("Matrix a:");
                Console.WriteLine(a);
                Console.WriteLine("Matrix b:");
                Console.WriteLine(b);
                Console.WriteLine("Result of a * b:");
                Console.WriteLine(mMul);

                Console.WriteLine("\n6. Transposition test:");
                MyMatrix original = new MyMatrix("1\t2\t3\n4\t5\t6");
                Console.WriteLine("Original (2x3):");
                Console.WriteLine(original);

                MyMatrix transposedCopy = original.GetTransponedCopy();
                Console.WriteLine("Transposed copy (GetTransponedCopy):");
                Console.WriteLine(transposedCopy);

                original.TransposeMe();
                Console.WriteLine("After TransposeMe():");
                Console.WriteLine(original);
                Console.WriteLine("\n8. Bonus: Determinant test:");
                MyMatrix detMatrix = new MyMatrix("2\t1\t1\n1\t3\t2\n1\t3\t5");
                Console.WriteLine("Matrix for determinant:");
                Console.WriteLine(detMatrix);
                Console.WriteLine($"Determinant: {detMatrix.CalcDeterminant()}");
                // Перевірка кешу (другий виклик спрацює миттєво з кешу)
                Console.WriteLine($"Determinant (cached): {detMatrix.CalcDeterminant()}");
                //MyMatrix e1 = new MyMatrix([[1, 2 ],[3]]);
                //MyMatrix e2 = new MyMatrix(["1 2 3", "4 5"]);
                //MyMatrix e3 = new MyMatrix("1\t2\t3\n4\t5");
                //MyMatrix e4 = new MyMatrix(["1 2", "3 abc"]);
                //MyMatrix e5 = new MyMatrix("1\tabc\n3\t4");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurred: {ex.Message}");
            }
        }
    }
}