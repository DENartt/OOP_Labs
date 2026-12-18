namespace Lab4Sem1
{
    internal class Program
    {
        static void testAPlusBSquare<T>(T a, T b) where T : IMyNumber<T>
        {
            Console.WriteLine("=== Starting testing (a+b)^2=a^2+2ab+b^2 with a = " + a + ", b = " + b + " ===");
            T aPlusB = a.Add(b);
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            Console.WriteLine("(a + b) = " + aPlusB);
            Console.WriteLine("(a+b)^2 = " + aPlusB.Multiply(aPlusB));
            Console.WriteLine(" = = = ");
            T curr = a.Multiply(a);
            Console.WriteLine("a^2 = " + curr);
            T wholeRightPart = curr;
            curr = a.Multiply(b);
            curr = curr.Add(curr);
            Console.WriteLine("2*a*b = " + curr);
            wholeRightPart = wholeRightPart.Add(curr);
            curr = b.Multiply(b);
            Console.WriteLine("b^2 = " + curr);
            wholeRightPart = wholeRightPart.Add(curr);
            Console.WriteLine("a^2+2ab+b^2 = " + wholeRightPart);
            Console.WriteLine("=== Finishing testing (a+b)^2=a^2+2ab+b^2 with a = " + a + ", b = " + b + " ===\n");
        }
        static void testSquaresDifference<T>(T a, T b) where T : IMyNumber<T>
        {
            Console.WriteLine("=== Starting testing (a-b) = (a^2-b^2)/(a+b) with a = " + a + ", b = " + b + " ===");
            T aMinusB = a.Subtract(b);
            Console.WriteLine("a - b = " + aMinusB);
            T a2 = a.Multiply(a);
            T b2 = b.Multiply(b);
            T diffSquares = a2.Subtract(b2);
            T aPlusB = a.Add(b);
            Console.WriteLine("a^2 - b^2 = " + diffSquares);
            Console.WriteLine("a + b = " + aPlusB);

            try
            {
                T rightPart = diffSquares.Divide(aPlusB);
                Console.WriteLine("(a^2 - b^2) / (a + b) = " + rightPart);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("=== Finishing testing (a-b) = (a^2-b^2)/(a+b) ===\n");
        }
        static void Main(string[] args)
        {
            testAPlusBSquare(new MyFrac(1, 3), new MyFrac(1, 6));
            testAPlusBSquare(new MyComplex(1, 3), new MyComplex(1, 6));

            testSquaresDifference(new MyFrac(1, 3), new MyFrac(1, 6));
            testSquaresDifference(new MyComplex(1, 3), new MyComplex(1, 6));

            testSquaresDifference(new MyFrac(1, 3), new MyFrac(-1, 3));
            testSquaresDifference(new MyComplex(1, 3), new MyComplex(-1, -3));

            Console.WriteLine("=== Testing MyFrac sorting ===");
            List<MyFrac> fractions = new List<MyFrac>
            {
                new MyFrac(3, 4),
                new MyFrac(1, 2),
                new MyFrac(-5, 6),
                new MyFrac(2, 8), 
                new MyFrac(0, 5) 
            };

            Console.WriteLine("Before sorting: " + string.Join(", ", fractions));
            fractions.Sort();
            Console.WriteLine("After sorting:  " + string.Join(", ", fractions));
        }
    }
}