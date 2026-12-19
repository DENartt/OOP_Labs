namespace Lab6Sem1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StreamWriter noFileWriter;
            StreamWriter badDataWriter;
            StreamWriter overflowWriter;

            try
            {
                noFileWriter = new StreamWriter("no_file.txt");
                badDataWriter = new StreamWriter("bad_data.txt");
                overflowWriter = new StreamWriter("overflow.txt");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Critical error: failed to create or update one of the output files (no_file.txt, bad_data.txt, or overflow.txt). Details: {ex.Message}");
                return;
            }

            long sum = 0;
            int count = 0;

            using (noFileWriter)
            using (badDataWriter)
            using (overflowWriter)
            {
                for (int i = 10; i <= 29; i++)
                {
                    string fileName = $"{i}.txt";
                    try
                    {
                        using (StreamReader reader = new StreamReader(fileName))
                        {
                            string line1 = reader.ReadLine();
                            string line2 = reader.ReadLine();

                            int num1 = int.Parse(line1);
                            int num2 = int.Parse(line2);

                            int product = checked(num1 * num2);

                            sum += product;
                            count++;
                        }
                    }
                    catch (FileNotFoundException)
                    {
                        noFileWriter.WriteLine(fileName);
                    }
                    catch (OverflowException)
                    {
                        overflowWriter.WriteLine(fileName);
                    }
                    catch (FormatException)
                    {
                        badDataWriter.WriteLine(fileName);
                    }
                    catch (ArgumentNullException)
                    {
                        badDataWriter.WriteLine(fileName);
                    }
                }
            }

            try
            {
                int checkZero = 1 / count;
                double average = (double)sum / count;
                Console.WriteLine($"Arithmetic mean of the calculated products: {average}");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("No valid products could be calculated (division by zero when calculating the average)");
            }
        }
    }
}