namespace S3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("請輸入一串以逗號分隔的數字: ");
            string input = Console.ReadLine();
            string[] num = input.Split(",");
            int[] i = new int[num.Length];

            int count = 0;
            foreach (string s in num) //foreach中可以直接放陣列，將提出的數字加入陣列
            {
                i[count] = int.Parse(s);
                count++; //要記得把數字一直加上去，否則會印出很多個0
            }

            Console.WriteLine("結果: ");
            for(int j=i.Length-1; j >= 0; j--)
            {
                Console.Write(i[j]);
                if (j > 0)
                {
                    Console.Write(",");
                }
            }
            
        }
    }
}
