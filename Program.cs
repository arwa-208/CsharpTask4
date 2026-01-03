namespace CsharpTask4
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter a list of numbers");
            string input=Console.ReadLine();

            int[] numbers=Array.ConvertAll(input.Split(' '),int.Parse) ;

            CountPositiveandNegative(numbers);

            static void CountPositiveandNegative(int[] numbers)
            {

                int positiveCount = 0;
                int negativeCount = 0;


                for (int i = 0; i < numbers.Length; i++)

                {

                    if (numbers[i] > 0)
                        positiveCount++;

                    else if (numbers[i] < 0)
                        negativeCount++;

                }

                Console.WriteLine("positive number:" + positiveCount);
                Console.WriteLine("negative number:" + negativeCount);


            }






        }
    }
}
