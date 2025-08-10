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
            int number;
            bool isparsed;
            do
            {
                Console.WriteLine("Please Enter the number : ");
                isparsed = int.TryParse(Console.ReadLine(), out number);
            } while (!isparsed);
            if (number <  0)
            {
               Console.WriteLine("Negative ");
            }
           else  if (number >= 0)
            {
                Console.WriteLine("Positive" );
             }

        }
    }
}
