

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
            Console.WriteLine("\n----------- Task 1 -----------\n");


            const int SizeA = 5;
            const int RowsB = 3;
            const int ColsB = 4;

            double[] arrA = new double[SizeA];
            double[,] arrB = new double[RowsB,ColsB];

            Console.WriteLine("Fill the array: ");
            
            for (int i = 0; i < SizeA;i++)
            {
                Console.Write($"[{i}]: ");
                double value = double.Parse(Console.ReadLine() ?? "0.0");
                arrA[i] = value;
            }

            Random random = new Random();

            for (int i = 0;i < RowsB;i++)
            {
                for (int j = 0; j < ColsB;j++)
                {
                    arrB[i, j] = random.NextDouble() * 9.0 + 1.0;
                }  
            }

            Console.WriteLine("User`s array: ");

            for (int i = 0; i < SizeA; i++)
            {
                Console.Write(arrA[i] + " ");
               
            }


            Console.WriteLine("\nMatrix: ");

            for (int i = 0; i < RowsB; i++)
            {
                for (int j = 0; j < ColsB; j++)
                {
                    Console.Write($"{arrB[i, j],10:F2}");
                }
                Console.WriteLine();
            }

            double globalMax = arrA.Max();
            double globalMin = arrA.Min();
            
            double totalSum = arrA.Sum();
            double sumEven = 0;
            double sumOdd = 0;


            double totalProduct = 1;

            for (int i = 0; i < SizeA; i++)
            {
                totalProduct *= arrA[i];
                if (arrA[i] % 2 == 0)
                    sumEven += arrA[i];
            }


            for (int i = 0; i < RowsB; i++)
            {
                for (int j = 0; j < ColsB; j++)
                {
                    if(arrB [i, j] > globalMax)
                        globalMax = arrB [i, j];

                    if (arrB[i, j] < globalMin)
                        globalMin = arrB[i, j];

                    totalSum += arrB [i, j];
                    totalProduct *= arrB[i,j];

                    if (j % 2 == 0)
                        sumOdd += arrB[i, j];

                }
               
            }

            Console.WriteLine($"\nGeneral maximum number: {globalMax:F2}");
            Console.WriteLine($"General minimum number: {globalMin:F2}");
            Console.WriteLine($"Total sum: {totalSum:F2}");
            Console.WriteLine($"Total product: {totalProduct,10:F2}");
            Console.WriteLine($"Sum of even numbers in user's array: {sumEven:F2}");
            Console.WriteLine($"Sum of odd numbers in matrix: {sumOdd:F2}");

            Console.WriteLine("\n------------------------------\n");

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
