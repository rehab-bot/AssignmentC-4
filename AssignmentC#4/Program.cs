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
            int[] arr = new int[5];

         for (int i = 0; i < arr.Length; i++)
            {
                bool isparsed;
                do
                {
                    Console.WriteLine($"Please Enter the number#{i + 1} : ");
                    isparsed = int.TryParse(Console.ReadLine(), out arr[i]);
              
                } while (!isparsed);
            }
                int sum = 0;
            double average;
            for (int i = 0; i < arr.Length; i++)
            {
              sum += arr[i];
            }
           double percentage = (sum / 500.0) * 100;
            average = (double)sum / arr.Length;
            Console.WriteLine($"The sum of the array is: {sum}");
            Console.WriteLine($"The average of the array is: {average}");
            Console.WriteLine($"the percentage = {percentage}%");




        }
    }

    }

