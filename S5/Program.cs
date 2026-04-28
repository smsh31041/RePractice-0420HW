namespace S5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("請輸入一個中華民國年份: ");
            string input = Console.ReadLine();
            int year = int.Parse(input);
            year = year + 1911;

            if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0))
            {
                Console.WriteLine($"民國{input}年是閏年");
            }
            else
            {
                Console.WriteLine($"民國{input}年不是閏年");
            }
            
        }
    }
}
