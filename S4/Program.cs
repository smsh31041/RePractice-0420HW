namespace S4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("請輸入一個整數: ");
            string input = Console.ReadLine();
            int num = int.Parse(input);

            for(int i=num; i > 0; i--)
            {
                int count = num - i + 1;
                for(int j = 0; j < count; j++)
                {
                    Console.Write(i);
                }
                Console.WriteLine();
            }
        }
    }
}
