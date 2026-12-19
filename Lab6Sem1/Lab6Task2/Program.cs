using Lab2Sem1;

namespace Lab6Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Test 1.Auto-fixing NonSquareMatrixException ===");
            MyMatrix rectMatrix = new MyMatrix(new double[,]
            {
                { 1, 2, 3 },
                { 4, 5, 6 }
            });

            try
            {
                Console.WriteLine($"Determinant: {rectMatrix.CalcDeterminant()}");
            }
            catch (NonSquareMatrixException ex)
            {
                Console.WriteLine($"Caught: {ex.Message}");
                Console.WriteLine($"Dimensions received: {ex.Height}x{ex.Width}");
                Console.WriteLine("Auto-fixing: cropping matrix to the largest possible square size");

                int size = Math.Min(ex.Height, ex.Width);
                double[,] squareData = new double[size, size];
                for (int i = 0; i < size; i++)
                {
                    for (int j = 0; j < size; j++)
                    {
                        squareData[i, j] = rectMatrix[i, j];
                    }
                }

                MyMatrix fixedMatrix = new MyMatrix(squareData);
                Console.WriteLine("Fixed matrix:");
                Console.WriteLine(fixedMatrix);
                Console.WriteLine($"Determinant of fixed matrix: {fixedMatrix.CalcDeterminant()}");
            }

            Console.WriteLine("\n=== Test 2.MatrixDimensionException (Jagged array) ===");
            try
            {
                double[][] badJagged =
                [
                    [1, 2],
                    [3, 4, 5]
                ];
                MyMatrix m = new MyMatrix(badJagged);
            }
            catch (MatrixDimensionException ex)
            {
                Console.WriteLine($"Caught: {ex.Message}");
            }

            Console.WriteLine("\n=== Test 3.MatrixDimensionException (Operators + and *) ===");
            MyMatrix m2x2 = new MyMatrix(new double[,] { { 1, 2 }, { 3, 4 } });
            MyMatrix m2x3 = new MyMatrix(new double[,] { { 1, 2, 3 }, { 4, 5, 6 } });

            try
            {
                MyMatrix sum = m2x2 + m2x3;
            }
            catch (MatrixDimensionException ex)
            {
                Console.WriteLine($"Caught on '+': {ex.Message}");
            }

            try
            {
                MyMatrix prod = m2x3 * m2x2;
            }
            catch (MatrixDimensionException ex)
            {
                Console.WriteLine($"Caught on '*': {ex.Message}");
            }

            Console.WriteLine("\n=== Test 4.Re-prompting the user ===");
            Console.WriteLine("Try entering invalid data first:");
            Console.WriteLine("  - non-number: 1 abc; 3 4");
            Console.WriteLine("  - different row lengths: 1 2; 3 4 5");
            Console.WriteLine("  - valid matrix: 1 2; 3 4");

            MyMatrix userMatrix = null;
            while (userMatrix == null)
            {
                try
                {
                    Console.Write("\nEnter matrix string: ");
                    string input = Console.ReadLine();
                    string formatted = (input ?? "").Replace(';', '\n');
                    userMatrix = new MyMatrix(formatted);
                }
                catch (MatrixFormatException ex)
                {
                    Console.WriteLine($"Caught MatrixFormatException: {ex.Message} (bad value: '{ex.InvalidValue}'). Please try again.");
                }
                catch (MatrixDimensionException ex)
                {
                    Console.WriteLine($"Caught MatrixDimensionException: {ex.Message}. Please try again.");
                }
                catch (MatrixException ex)
                {
                    Console.WriteLine($"Caught MatrixException: {ex.Message}. Please try again.");
                }
            }

            Console.WriteLine("\nSuccessfully created matrix:");
            Console.WriteLine(userMatrix);
        }
    }
}
