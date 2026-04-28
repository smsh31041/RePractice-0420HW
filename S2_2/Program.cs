namespace S2_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("請輸入一串數字並以逗號分隔開: ");
            string input = Console.ReadLine();
            string[] all = input.Split(","); //split要用在陣列
            List<int> odd = new List<int>();
            List<int> even = new List<int>();

            foreach(string s in all)
            {
                int i = int.Parse(s);
                if(i%2 == 0)
                {
                    even.Add(i);
                }
                else
                {
                    odd.Add(i);
                }
            }
            even.Sort(); //比起陣列要用Array.Sort(even); List只需要宣告List名稱.sort();
            odd.Sort();
            Console.WriteLine($"奇數: {string.Join(',',odd)}");
            Console.WriteLine($"偶數: {string.Join(',', even)}");

        }
    }
}
