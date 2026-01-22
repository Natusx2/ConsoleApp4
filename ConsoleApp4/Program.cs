namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // -------- Task 4 --------
            Console.WriteLine("TASK 4: Fibonacci numbers in a range");

            Console.Write("Enter minimum value: ");
            int min = int.Parse(Console.ReadLine());

            Console.Write("Enter maximum value: ");
            int max = int.Parse(Console.ReadLine());

            if (min > max)
            {
                int temp = min;
                min = max;
                max = temp;
            }

            long a = 0, b = 1;

            Console.WriteLine("Fibonacci numbers in the given range:");

            while (a <= max)
            {
                if (a >= min)
                    Console.Write(a + " ");

                long c = a + b;
                a = b;
                b = c;
            }

            Console.WriteLine("\n");

            // -------- Task 5 --------
            Console.WriteLine("TASK 5: Numbers from A to B");

            Console.Write("Enter A (A < B): ");
            int A = int.Parse(Console.ReadLine());

            Console.Write("Enter B: ");
            int B = int.Parse(Console.ReadLine());

            for (int i = A; i <= B; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write(i + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine();

            // -------- Task 6 --------
            Console.WriteLine("TASK 6: Draw a line");

            Console.Write("Enter line length: ");
            int length = int.Parse(Console.ReadLine());

            Console.Write("Enter fill character: ");
            char symbol = Console.ReadKey().KeyChar;
            Console.WriteLine();

            Console.Write("Direction (horizontal / vertical): ");
            string direction = Console.ReadLine().ToLower();

            if (direction == "horizontal")
            {
                for (int i = 0; i < length; i++)
                    Console.Write(symbol);
            }
            else if (direction == "vertical")
            {
                for (int i = 0; i < length; i++)
                    Console.WriteLine(symbol);
            }
            else
            {
                Console.WriteLine("Invalid direction!");
            }





        }
    }
}
