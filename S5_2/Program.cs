namespace S5_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("請輸入一個中華民國年份: ");
            string input = Console.ReadLine();
            int year = int.Parse(input);
            year = year + 1911;
            bool isLeap = DateTime.IsLeapYear(year);

            if (isLeap)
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
