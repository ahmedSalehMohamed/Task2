namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[] { 1, 2, 3 };

            List<string> options = new List<string>
            {
                "P - Print numbers",
                "A - Add a number",
                "M - Display Mean of the numbers",
                "S - Display the smallest number",
                "L - Display the largest number",
                "F - Find a number in the list",
                "C - Clear the list",
                "Q - Quit",
            };

            string userOption = "";

            while (userOption != "Q")
            {
                Console.WriteLine("Menu Options:");
                for (int i=0; i<options.Count;i++)
                {
                    Console.WriteLine(options[i]);
                }

                Console.Write("Enter your choice: ");
                userOption = Console.ReadLine().ToUpper();

                switch (userOption)
                {
                    case "P":
                        if (numbers.Length == 0)
                        {
                            Console.WriteLine("[] - the list is empty");
                        }
                        else
                        {
                            Console.Write("[ ");
                            foreach (var n in numbers)
                                Console.Write(n + " ");
                            Console.WriteLine("]");
                        }
                        break;

                    case "A":
                        Console.Write("Enter a number to add: ");
                        if (int.TryParse(Console.ReadLine(), out int numberToAdd))
                        {
                            var list = numbers.ToList();
                            list.Add(numberToAdd);
                            numbers = list.ToArray();
                            Console.WriteLine($"{numberToAdd} added.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid input.");
                        }
                        break;

                    case "M":
                        if (numbers.Length == 0)
                            Console.WriteLine("The list is empty.");
                        else
                        {
                            int sum = 0;

                            for (int i = 0; i < numbers.Length; i++)
                            {
                                sum += numbers[i];
                            }

                            double mean = (double)sum / numbers.Length;
                            Console.WriteLine($"Mean = {mean}");
                        }
                        break;

                    case "S":
                        if (numbers.Length == 0)
                            Console.WriteLine("The list is empty.");
                        else
                        {
                            int smallest = numbers[0];

                            for (int i = 1; i < numbers.Length; i++)
                            {
                                if (numbers[i] < smallest)
                                {
                                    smallest = numbers[i];
                                }
                            }

                            Console.WriteLine($"Smallest = {smallest}");
                        }
                        break;

                    case "L":
                        if (numbers.Length == 0)
                            Console.WriteLine("The list is empty.");
                        else
                        {
                            int largest = numbers[0];

                            for (int i = 1; i < numbers.Length; i++)
                            {
                                if (numbers[i] > largest)
                                {
                                    largest = numbers[i];
                                }
                            }
                            Console.WriteLine($"largest = {largest}");
                            
                        }
                        break;

                    case "F":
                        Console.Write("Enter number to find: ");

                        if (int.TryParse(Console.ReadLine(), out int find))
                        {
                            bool isFound = false;

                            for (int i = 0; i < numbers.Length; i++)
                            {
                                if (numbers[i] == find)
                                {
                                    isFound = true;
                                    break;
                                }
                            }

                            if (isFound)
                            {
                                Console.WriteLine("Number found.");
                            }
                            else
                            {
                                Console.WriteLine("Number not found.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid input.");
                        }
                        break;

                    case "C":
                        numbers = new int[] { };
                        Console.WriteLine("List cleared.");
                        break;

                    case "Q":
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Unknown option.");
                        break;
                }
            }

            Console.ReadKey();
        }
    }
}
