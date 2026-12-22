

namespace ArraysAndStrings
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choice = -1;
            Console.WriteLine("Let’s try it!\n");

            do
            {
                Console.WriteLine("1. Task 1");
                Console.WriteLine("2. Task 2");
                Console.WriteLine("3. Task 3");
                Console.WriteLine("4. Task 4");
                Console.WriteLine("5. Task 5");
                Console.WriteLine("6. Task 6");
                Console.WriteLine("7. Task 7");
                Console.WriteLine("8. Task 8");
                Console.WriteLine("9. Task 9");
                Console.WriteLine("0. Exit");
                Console.Write("Your choice: ");
                choice = int.Parse(Console.ReadLine() ?? "0");

                switch (choice)
                {
                    case 1:
                        task1();
                        break;
                    case 2:
                        task2();
                        break;
                    case 3:
                        task3();
                        break;
                    case 4:
                        task4();
                        break;
                    case 5:
                        task5();
                        break;
                    case 6:
                        task6();
                        break;
                    case 7:
                        task7();
                        break;
                    case 8:
                        task8();
                        break;
                    case 9:
                        task9();
                        break;
                    case 0:
                        Console.WriteLine("Bye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

            } while (choice != 0);

        }
        static void task1()
        {

        }

        static void task2()
        {

        }

        static void task3()
        {

        }

        static void task4()
        {

        }

        static void task5()
        {

        }

        static void task6()
        {

        }

        static void task7()
        {

        }

        static void task8()
        {

        }

        static void task9()
        {

        }
    }
}
