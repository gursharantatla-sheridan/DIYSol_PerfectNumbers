namespace DIYSol_PerfectNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 2; i <= 1000; i++)
            {
                if (IsPerfect(i))
                    Console.WriteLine(i + "\t = " + DisplayFactors(i));
            }
        }

        static bool IsPerfect(int num)
        {
            int sum = 0;

            for (int i = 1; i < num; i++)
            {
                if (num % i == 0)
                    sum += i;
            }

            if (sum == num)
                return true;
            else
                return false;
        }

        static string DisplayFactors(int num)
        {
            string str = "";
            int sum = 0;

            for (int i = 1; i < num; i++)
            {
                if (num % i == 0)
                {
                    sum += i;
                    str += i + " + ";
                }
            }

            str = str.Trim(' ', '+', ' ') + " = " + sum;
            return str;
        }
    }
}
