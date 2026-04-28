namespace RePractice_0420HW
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("請輸入一個整數: ");
            int input = int.Parse(Console.ReadLine());
            if(input%2 == 0)
            {
                Console.WriteLine($"數字{input}為偶數");
            }
            else
            {
                Console.WriteLine($"數字{input}為奇數");
            }
        }
    }
}
