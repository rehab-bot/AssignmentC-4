using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AssignmentC_4
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region EX01
            //int number;
            //bool isparsed;
            //do
            //{
            //    Console.WriteLine("Please Enter the number : ");
            //    isparsed = int.TryParse(Console.ReadLine(), out number);
            //} while (!isparsed);
            //if (number % 3 == 0 && number % 4 == 0)
            //{
            //    Console.WriteLine("YES.");
            //}
            //else
            //{
            //    Console.WriteLine("NO");
            //} 
            #endregion
            #region EX02
            //int number;
            //bool isparsed;
            //do
            //{
            //    Console.WriteLine("Please Enter the number : ");
            //    isparsed = int.TryParse(Console.ReadLine(), out number);
            //} while (!isparsed);
            //if (number < 0)
            //{
            //    Console.WriteLine("Negative ");
            //}
            //else if (number >= 0)
            //{
            //    Console.WriteLine("Positive");
            //}

            #endregion
            #region EX03
            //int number1, number2, number3;
            //bool isparsed;
            //do
            //{
            //    Console.WriteLine("Please Enter the number#1 : ");
            //    isparsed = int.TryParse(Console.ReadLine(), out number1);
            //} while (!isparsed);
            //do
            //{
            //    Console.WriteLine("Please Enter the number#2 : ");
            //    isparsed = int.TryParse(Console.ReadLine(), out number2);
            //} while (!isparsed);
            //do
            //{
            //    Console.WriteLine("Please Enter the number#3 : ");
            //    isparsed = int.TryParse(Console.ReadLine(), out number3);
            //} while (!isparsed);
            //if (number1 >= number2 && number1 >= number3 && number2 >= number3)
            //{
            //    Console.WriteLine($" max element ={number1}");
            //    Console.WriteLine($" min element ={number3}");

            //}
            //else if (number1 >= number2 && number1 >= number3 && number3 >= number2)
            //{
            //    Console.WriteLine($" max element ={number1}");
            //    Console.WriteLine($" min element ={number2}");
            //}
            //else if (number2 >= number1 && number2 >= number3 && number1 >= number3)
            //{
            //    Console.WriteLine($" max element ={number2}");
            //    Console.WriteLine($" min element ={number1}");
            //}
            //else if (number2 >= number1 && number2 >= number3 && number3 >= number1)
            //{
            //    Console.WriteLine($" max element ={number2}");
            //    Console.WriteLine($" min element ={number1}");
            //}
            //else if (number3 >= number1 && number3 >= number2 && number2 >= number1)
            //{
            //    Console.WriteLine($" max element ={number3}");
            //    Console.WriteLine($" min element ={number1}");
            //}
            //else if (number3 >= number1 && number3 >= number2 && number1 >= number2)
            //{
            //    Console.WriteLine($" max element ={number3}");
            //    Console.WriteLine($" min element ={number2}");
            //}

            #endregion
            #region EX04
            //int number;
            //bool isparsed;
            //do
            //{
            //    Console.WriteLine("Please Enter the number : ");
            //    isparsed = int.TryParse(Console.ReadLine(), out number);
            //} while (!isparsed);
            //if (number % 2 == 0)
            //{
            //    Console.WriteLine("the number is even");
            //}
            //else
            //{
            //    Console.WriteLine("the number is odd");
            //}

            #endregion
            #region EX05
            //char character;
            //bool isparsed;
            //do
            //{
            //    Console.WriteLine("Please Enter the number : ");
            //    isparsed = char.TryParse(Console.ReadLine(), out character);
            //} while (!isparsed);

            //switch (character)
            //{
            //    case 'a':
            //    case 'e':
            //    case 'i':
            //    case 'o':
            //    case 'u':
            //    case 'A':
            //    case 'E':
            //    case 'I':
            //    case 'O':
            //    case 'U':

            //        Console.WriteLine("The character is a vowel.");
            //        break;
            //    default:
            //        Console.WriteLine("The character is a consonant.");
            //        break;
            //}
            #endregion
            #region EX06
            //int number;
            //bool isparsed;
            //do
            //{
            //    Console.WriteLine("Please Enter the number : ");
            //    isparsed = int.TryParse(Console.ReadLine(), out number);
            //} while (!isparsed);
            //for (int i = 1; i <= number; i++)
            //{

            //    Console.Write($" {i}");
            //}

            #endregion
            #region EX07
            //int number;
            //bool isparsed;
            //do
            //{
            //    Console.WriteLine("Please Enter the number : ");
            //    isparsed = int.TryParse(Console.ReadLine(), out number);
            //} while (!isparsed);
            //for (int i = 1; i <= 12; i++)
            //{
            //    Console.WriteLine(number * i);

            //}
            #endregion
            #region EX08
            //int number;
            //bool isparsed;
            //do
            //{
            //    Console.WriteLine("Please Enter the number : ");
            //    isparsed = int.TryParse(Console.ReadLine(), out number);
            //} while (!isparsed);
            //for (int i = 1; i <= number; i++)
            //{
            //    if (i % 2 == 0)
            //    {
            //        Console.Write($" {i} ");
            //    }
            //    else
            //    {
            //        continue;
            //    }

            //}   
            #endregion
            #region EX09
            //int number1 , number2;
            //bool isparsed;
            //int Result = 1;
            //do
            //{
            //    Console.WriteLine("Please Enter the number#1 : ");
            //    isparsed = int.TryParse(Console.ReadLine(), out number1);
            //} while (!isparsed);
            //do
            //{
            //    Console.WriteLine("Please Enter the number#2 : ");
            //    isparsed = int.TryParse(Console.ReadLine(), out number2);
            //} while (!isparsed);

            //for (int i = 1; i <= number2; i++)
            //{
            //    Result *= number1;
            //}
            //Console.WriteLine(Result);


            #endregion
            #region EX10
            //   int[] arr = new int[5];

            //for (int i = 0; i < arr.Length; i++)
            //   {
            //       bool isparsed;
            //       do
            //       {
            //           Console.WriteLine($"Please Enter the number#{i + 1} : ");
            //           isparsed = int.TryParse(Console.ReadLine(), out arr[i]);

            //       } while (!isparsed);
            //   }
            //       int sum = 0;
            //   double average;
            //   for (int i = 0; i < arr.Length; i++)
            //   {
            //     sum += arr[i];
            //   }
            //  double percentage = (sum / 500.0) * 100;
            //   average = (double)sum / arr.Length;
            //   Console.WriteLine($"The sum of the array is: {sum}");
            //   Console.WriteLine($"The average of the array is: {average}");
            //   Console.WriteLine($"the percentage = {percentage}%");

            #endregion
            #region EX11
            //int number;
            //bool isparsed;
            //do
            //{
            //    Console.WriteLine("Please Enter the number : ");
            //    isparsed = int.TryParse(Console.ReadLine(), out number);
            //} while (!isparsed);

            //switch (number)
            //{
            //    case 1:

            //    case 3:
            //    case 4:
            //    case 5:
            //    case 6:
            //    case 7:

            //        Console.WriteLine("Days in Month: 31");
            //    break;
            //        case 8:
            //        case 9:
            //        case 10:
            //        case 11:
            //        case 12:
            //            Console.WriteLine("Days in Month: 30");
            //            break;
            //        case 2:

            //        Console.WriteLine("Days in Month: 28");
            //        break;
            //        default:
            //        {
            //            Console.WriteLine("Invalid month number. Please enter a number between 1 and 12.");
            //            break;
            //        }
            //}   
            #endregion
            #region EX12
            //int number1, number2;
            //char operation;
            //char continueCalculation;
            //do
            //{
            //    Console.WriteLine("Enter first number:");
            //    number1 = int.Parse(Console.ReadLine());
            //    Console.WriteLine("Enter second number:");
            //    number2 = int.Parse(Console.ReadLine());
            //    Console.WriteLine("Enter operation (+, -, *, /):");
            //    operation = char.Parse(Console.ReadLine());
            //    switch (operation)
            //    {
            //        case '+':
            //            Console.WriteLine($"The result is: {number1 + number2}");
            //            break;
            //        case '-':
            //            Console.WriteLine($"The result is: {number1 - number2}");
            //            break;
            //        case '*':
            //            Console.WriteLine($"The result is: {number1 * number2}");
            //            break;
            //        case '/':
            //            if (number2 != 0)
            //            {
            //                Console.WriteLine($"The result is: {number1 / number2}");
            //            }
            //            else
            //            {
            //                Console.WriteLine("Cannot divide by zero.");
            //            }
            //            break;
            //        default:
            //            Console.WriteLine("Invalid operation.");
            //            break;

            //    }
            //    Console.WriteLine("continue y/n");
            //    continueCalculation = char.Parse(Console.ReadLine());


            //} while (continueCalculation == 'y' || continueCalculation == 'Y'); ;

            #endregion
            #region EX13
            //    Console.WriteLine("Please Enter String of Characters: ");
            //    string s= Console.ReadLine();
            //        string reversed = "";
            //        for (int i = s.Length - 1; i >= 0; i--)
            //        {
            //            reversed += s[i];
            //        }

            //        Console.WriteLine($"Reversed string: { reversed}");


            #endregion
            #region EX14
            //int number, minder, divider, reversed = 0;
            //bool isparsed;
            //do
            //{
            //    Console.WriteLine("Please Enter the number : ");
            //    isparsed = int.TryParse(Console.ReadLine(), out number);
            //} while (!isparsed);
            //int i = 0;
            //while (number != 0)
            //{

            //    minder = number % 10;
            //    divider = number / 10;

            //    reversed = minder + (reversed * 10);
            //    number = divider;
            //    i++;
            //}
            //  Console.WriteLine($"Reversed integer: {reversed}"); 
            #endregion
            #region EX15
            //int start, end;
            //bool isparsed;
            //do
            //{
            //    Console.WriteLine("Please Enter the start number : ");
            //    isparsed = int.TryParse(Console.ReadLine(), out start);
            //} while (!isparsed);
            //do
            //{
            //    Console.WriteLine("Please Enter the end number : ");
            //    isparsed = int.TryParse(Console.ReadLine(), out end);
            //} while (!isparsed);
            //for (int i = start; i <= end; i++)
            //{
            //  if (IsPrime(i))
            //    {
            //        Console.Write($" { i}");
            //    }
            //    else
            //    {
            //        continue;
            //    }

            //}
            //static bool IsPrime(int number)
            //{
            //    if (number <= 1) return false;

            //    for (int i = 2; i <= Math.Sqrt(number); i++)
            //    {
            //        if (number % i == 0)
            //            return false;
            //    }
            //    return true;
            //} 
            #endregion
            int number;
            bool isparsed;
            do
            {
                Console.WriteLine("Please Enter the number : ");
                isparsed = int.TryParse(Console.ReadLine(), out number);
            } while (!isparsed);
            int divider;
            string binary = "";
            while (number != 0)
            {
                divider = number % 2;
                binary = divider + binary;
                number = number / 2;
            }
            Console.WriteLine($"Binary representation: {binary}");
            #region EX19
            //int max;

            //bool isparsed;
            //do
            //{
            //    Console.WriteLine($"Please Enter the number : ");
            //    isparsed = int.TryParse(Console.ReadLine(), out max);
            //} while (!isparsed);

            //int[,] arr = new int[max, max];

            //for (int i = 0; i < arr.GetLength(0); i++)
            //{
            //    for (int j = 0; j < arr.GetLength(1); j++)
            //    {
            //        bool isparsed2;
            //        do
            //        {
            //            Console.WriteLine($"Please Enter the number at position [{i},{j}] : ");
            //            isparsed2 = int.TryParse(Console.ReadLine(), out arr[i, j]);
            //        } while (!isparsed2);
            //    }

            //}
            //for (int i = 0; i < arr.GetLength(0); i++)
            //{
            //    for (int j = 0; j < arr.GetLength(1); j++)
            //    {
            //        Console.WriteLine(arr[i, j]);
            //    }
            //} 
            #endregion
            #region EX20
            //int[] arr = new int[5];
            //int sum = 0;
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    bool isparsed;
            //    do
            //    {
            //        Console.WriteLine($"Please Enter the number#{i + 1} : ");
            //        isparsed = int.TryParse(Console.ReadLine(), out arr[i]);
            //    } while (!isparsed);
            //}
            //for (int i = 0; i < arr.Length; i++)
            //{
            //   sum+= arr[i];
            //}
            //Console.WriteLine($"sum of array : {sum}");

            #endregion


        }
    }
        }

