

using static System.Runtime.InteropServices.JavaScript.JSType;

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
                Console.WriteLine("\n1. Task 1");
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
                        Task1();
                        break;
                    case 2:
                        Task2();
                        break;
                    case 3:
                        Task3_8();
                        break;
                    case 4:
                        Task4();
                        break;
                    case 5:
                        Task5();
                        break;
                    case 6:
                        Task6();
                        break;
                    case 7:
                        Task7();
                        break;
                    case 8:
                        Task3_8();
                        break;
                    case 9:
                        Task9();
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
        static void Task1()
        {
            Console.WriteLine("\n----------- Task 1 -----------\n");


            const int SizeA = 5;
            const int RowsB = 3;
            const int ColsB = 4;

            double[] arrA = new double[SizeA];
            double[,] arrB = new double[RowsB,ColsB];

            Console.WriteLine("Enter the array values:");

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

            Console.WriteLine("Your array:");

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

            Console.WriteLine($"\nOverall maximum value: {globalMax:F2}");
            Console.WriteLine($"Overall minimum value: {globalMin:F2}");
            Console.WriteLine($"Total sum: {totalSum:F2}");
            Console.WriteLine($"Total product: {totalProduct,10:F2}");
            Console.WriteLine($"Sum of even numbers in user's array: {sumEven:F2}");
            Console.WriteLine($"Sum of odd numbers in matrix: {sumOdd:F2}");

            Console.WriteLine("\n------------------------------\n");
        }

        static void Task2()  
        {
            Console.WriteLine("\n----------- Task 2 -----------\n");


            const int Rows = 5;
            const int Cols = 5;

            int[,] arr = new int[Rows,Cols];

            Random random = new Random();

            for (int i = 0; i < Rows; i++)
            {
                for(int j = 0;j < Cols; j++)
                {
                    arr[i,j] = random.Next(-100,101);
                }
            }


            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                {
                   Console.Write(arr[i, j] + " ");
                }

                Console.WriteLine();
            }

            int min = arr[0, 0];
            int minIndexRow = 0;
            int minIndexCol = 0;

            int max = arr[0, 0];
            int maxIndexRow = 0;
            int maxIndexCol = 0;

            for (int i = 0; i < Rows;i++)
            {
                for (int j = 0; j < Cols;j++)
                {
                    if (arr[i,j] < min )
                    {
                        min = arr[i,j];
                        minIndexRow = i;
                        minIndexCol = j;
                    }

                    if (arr[i, j] > max)
                    {
                        max = arr[i, j];
                        maxIndexRow = i;
                        maxIndexCol = j;
                    }
                }
            }

            int minIndex = minIndexRow * Cols + minIndexCol;
            int maxIndex = maxIndexRow * Cols + maxIndexCol;

            if (minIndex > maxIndex)
            {
                int temp = minIndex;
                minIndex = maxIndex;
                maxIndex = temp;
            }

            int sum = 0;

            for (int k = minIndex + 1; k < maxIndex; k++)
            {
                int row = k / Cols;
                int col = k % Cols;

                sum += arr[row, col];
            }


            Console.WriteLine($"\nSum of the elements between the minimum and maximum values: {sum}");

            Console.WriteLine("\n------------------------------\n");


        }

        static void Task3_8()
        {
            Console.WriteLine("\n----------- Task 3 -----------\n");

            Console.Write("Enter text: ");
            string text = Console.ReadLine() ?? "";
            int shift;

            while (true)
            {
                Console.Write("Enter a shift (1-26): ");
                shift = int.Parse(Console.ReadLine() ?? "0");

                if (shift <= 0)
                {
                    Console.WriteLine("Invalid input! Shift must be greater than zero.");
                }
                else if (shift > 26)
                {
                    Console.WriteLine("Invalid input! Shift must be between 1 and 26.");
                }

                else
                {
                    break;
                }
            }

            char[] chars = text.ToCharArray();

            for (int i = 0; i < text.Length; i++)
            {
                int num = (int)chars[i];

                if (num >= 'A' && num <= 'Z')
                {
                    num -= 'A';
                    num = (num + shift) % 26;
                    num += 'A';

                    chars[i] = (char)num;
                }
                
                else if (num >= 'a' && num <= 'z')
                {
                    num -= 'a';
                    num = (num + shift) % 26;
                    num += 'a';

                    chars[i] = (char)num;
                }
            }

            string result = new string(chars);
            
            Console.WriteLine($"Encrypted text: {result}");

            for (int i = 0; i < text.Length; i++)
            {
                int num = (int)chars[i];

                if (num >= 'A' && num <= 'Z')
                {
                    num -= 'A';
                    num = (num - shift + 26) % 26;
                    num += 'A';

                    chars[i] = (char)num;
                }

                else if (num >= 'a' && num <= 'z')
                {
                    num -= 'a';
                    num = (num - shift + 26) % 26;
                    num += 'a';

                    chars[i] = (char)num;
                }
            }
             
            string result2 = new string(chars);

            Console.WriteLine($"Decrypted text: {result2}");


            Console.WriteLine("\n------------------------------\n");
        }

        static void Task4()
        {
            void showMatrix(int Rows,int Cols, int[,] arr1,int[,] arr2)
            {
                Console.WriteLine("Matrix 1:");

                for (int i = 0; i < Rows; i++)
                {
                    for (int j = 0; j < Cols; j++)
                    {
                        Console.Write(arr1[i, j] + " ");
                    }
                    Console.WriteLine();
                }

                Console.WriteLine("\nMatrix 2:");

                for (int i = 0; i < Rows; i++)
                {
                    for (int j = 0; j < Cols; j++)
                    {
                        Console.Write(arr2[i, j] + " ");
                    }
                    Console.WriteLine();
                }
            }
            
            Console.WriteLine("\n----------- Task 4 -----------\n");

            const int Rows = 3;
            const int Cols = 3;

            int[,] arr1 = new int[Rows, Cols];
            int[,] arr2 = new int[Rows, Cols];
            int[,] arr3 = new int[Rows, Cols];

            Random random = new Random();

           for (int i = 0; i < Rows;i++)
            {
                for (int j = 0; j < Cols;j++ )
                {
                    arr1[i, j] = random.Next(1, 11);
                    arr2[i, j] = random.Next(1, 11);
                }
            }

            showMatrix(Rows, Cols, arr1, arr2);

            Console.WriteLine("\n1. Multiply a matrix by a number");
            Console.WriteLine("2. Add matrices");
            Console.WriteLine("3. Multiply matrices");
            Console.Write("Your choice: ");
            int choice = int.Parse(Console.ReadLine() ?? "0");

            switch (choice)
            {
                case 1:

                    Console.Write("Enter a number: ");
                    int n = int.Parse(Console.ReadLine() ?? "0");


                    for (int i = 0; i < Rows; i++)
                    {
                        for (int j = 0; j < Cols; j++)
                        {
                            arr1[i, j] *= n;
                            arr2[i, j] *= n;
                        }
                    }
                    Console.WriteLine("\nAfter multiplication: \n");

                    showMatrix(Rows, Cols, arr1, arr2);
                    break;
                case 2:
                   
                        for (int i = 0; i < Rows; i++)
                        {
                            for (int j = 0; j < Cols; j++)
                            {
                                arr3[i, j] = arr1[i, j] + arr2[i, j];
                            }
                        }

                    Console.WriteLine("\nResult of Matrix 1 + Matrix 2:");

                    for (int i = 0; i < Rows; i++)
                    {
                        for (int j = 0; j < Cols; j++)
                        {
                            Console.Write(arr3[i, j] + " ");
                        }

                        Console.WriteLine();
                    }

                    break;
                case 3:
                    for (int i = 0; i < Rows; i++)
                    {
                        for (int j = 0; j < Cols; j++)
                        {
                            arr3[i, j] = arr1[i, j] * arr2[i, j];
                        }
                    }

                    Console.WriteLine("\nResult of Matrix 1 * Matrix 2:");

                    for (int i = 0; i < Rows; i++)
                    {
                        for (int j = 0; j < Cols; j++)
                        {
                            Console.Write(arr3[i, j] + " ");
                        }

                        Console.WriteLine();
                    }
                    break;
                
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            Console.WriteLine("\n------------------------------\n");
        }

        static void Task5()
        {
            Console.WriteLine("\n----------- Task 5 -----------\n");

            Console.Write("Enter a mathematical expression (only with - and + operators): ");
            string expression = Console.ReadLine() ?? "";
            char[] chars = expression.ToCharArray();
            bool isCorrect = true;

            for (int i = 0;i < chars.Length;i++)
            {
                if (!char.IsDigit(chars[i]) &&
                    chars[i] != '+' &&
                    chars[i] != '-' &&
                    chars[i] != ' ')
                {
                    Console.WriteLine("Invalid mathematical expression.");
                    isCorrect = false;
                    break;
                }
            }
            

            if (isCorrect)
            {

                int result = 0;
                int number = 0;
                char? operation = null;

                for (int i = 0; i < chars.Length;i++)
                {
                    if (char.IsDigit(chars[i]))
                    {
                        number = number * 10 + (chars[i] - '0');
                    }
                    else if (chars[i] == '+')
                    {
                        if (operation == null)
                        {
                            result = number;
                            number = 0;
                        }
                        else if (operation == '+')
                        {
                            result += number;
                            number = 0;
                        }
                        else if (operation == '-')
                        {
                            result -= number;
                            number = 0;
                        }
                        operation = '+';
                    }
                    else if (chars[i] == '-')
                    {
                        if (operation == null)
                        {
                            result = number;
                            number = 0;

                        }
                        else if (operation == '+')
                        {
                            result += number;
                            number = 0;
                        }
                        else if (operation == '-')
                        {
                            result -= number;
                            number = 0;
                        }
                        operation = '-';
                    }
                }

                if (operation == '+')
                {
                    result += number;
                }
                else if (operation == '-')
                {
                    result -= number;
                }
                else
                {
                    result = number;
                }

                Console.WriteLine($"{expression} = {result}");

                Console.WriteLine("\n------------------------------\n");
            }

        }

        static void Task6()
        {
            Console.WriteLine("\n----------- Task 6 -----------\n");
           
            Console.Write("Enter text: ");
            string text = Console.ReadLine() ?? "";

            char[] chars = text.ToCharArray();

            for (int i = 0; i < chars.Length; i++)
            {
                if (i == 0)
                {
                    if (char.IsWhiteSpace(chars[i]))
                    { 
                        while (i < chars.Length && char.IsWhiteSpace(chars[i]))
                            i++;
                        chars[i] = char.ToUpper(chars[i]);
                    }
                    else
                        chars[i] = char.ToUpper(chars[i]);
                }

                    if ((chars[i] == '.' || chars[i] == '!' || chars[i] == '?') && (i + 1) < chars.Length)
                    {
                        if (char.IsWhiteSpace(chars[i + 1]))
                        {
                            while (i + 1 < chars.Length && char.IsWhiteSpace(chars[i + 1]))
                                i++;
                            
                            chars[i + 1] = char.ToUpper(chars[i + 1]);
                        }
                        
                        else
                            chars[i + 1] = char.ToUpper(chars[i + 1]);
                    }
            }
                
            string result = new string(chars);
            
            Console.WriteLine();
            Console.WriteLine(result);

            Console.WriteLine("\n------------------------------\n");

        }

        static void Task7()
        {
            Console.WriteLine("\n----------- Task 7 -----------\n");

            Console.Write("Enter text: ");
            string text = Console.ReadLine() ?? "";
            Console.Write("Enter unacceptable word: ");
            string unacceptableWord = Console.ReadLine() ?? "";

            bool isFound = false;
            char[] textChars = text.ToCharArray();

            int replacementsCount = 0;

           for (int i = 0; i < textChars.Length; i++)
            {
                int wordLength = 0;
                int end = i;
                isFound = false;

                if (textChars[i] == unacceptableWord[0])
                {

                    while (end < textChars.Length && !char.IsWhiteSpace(textChars[end]))
                    {
                        end++;
                        wordLength++;
                    }
                    
                    if (wordLength == unacceptableWord.Length)
                    {
                        isFound = true;
                        
                        for (int j = i; j < end; j++)
                        {
                            if (textChars[j] != unacceptableWord[j - i])
                            {
                                isFound = false;
                                break;
                            }
                        }
                    }

                    if (isFound)
                    {
                        for (int j = i; j < end; j++)
                        {
                            textChars[j] = '*';
                        }
                        replacementsCount++;
                    }
                }
            }

            if (replacementsCount > 0)
            {
                string result = new string(textChars);
                Console.WriteLine(result);
                Console.WriteLine($"\nReplacement count: {replacementsCount}");
            }  
            else
            {
                Console.WriteLine("The word was not found.");
            }

            Console.WriteLine("\n------------------------------\n");
        }

        static void Task9()
        {
            Console.WriteLine("\n----------- Task 9 -----------\n");

            Console.Write("Enter the number of rows: ");
            int rows = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Enter the number of cols: ");
            int cols = int.Parse(Console.ReadLine() ?? "0");


            Console.Write("Enter a number to multiply: ");
            int num = int.Parse(Console.ReadLine() ?? "0");

            int[,] arr = new int[rows, cols];

            Random random = new Random();

            for (int i = 0; i < rows;i++)
            {
                for (int j = 0; j < cols;j++)
                {
                    arr[i, j] = random.Next(0, 101);
                    arr[i, j] *= num;
                }
            }

            Console.WriteLine("\nYour matrix: \n");

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(arr[i, j] + " ");
                }

                Console.WriteLine();
            }

            Console.WriteLine("\n------------------------------\n");
        }
    }
}
