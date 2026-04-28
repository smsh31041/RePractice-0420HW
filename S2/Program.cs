namespace S2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("請輸入一串數字並以逗號分隔開: ");
            string input = Console.ReadLine();
            string[] num = input.Split(','); //split方法要說明用甚麼分割
            int oddnumber = 0;
            int evennumber = 0;

            foreach(string s in num) //foreach只能放字串
            {
                int i = int.Parse(s);
                if (i % 2 == 0) //if放在foreach內不須再宣告一個新的變數 (此步驟定義陣列長度)
                {
                    evennumber++;
                }
                else
                {
                    oddnumber++;
                }
            }
            int[] odd = new int[oddnumber];
            int[] even = new int[evennumber];
            int oddcount = 0;
            int evencount = 0;

            foreach (string s in num)
            {
                int i = int.Parse(s);
                if (i % 2 == 0)
                {
                    even[evencount] = i;
                    evencount++;
                }
                else
                {
                    odd[oddcount] = i;
                    oddcount++;
                }
            }

            Array.Sort(odd);
            Array.Sort(even);
            Console.WriteLine($"奇數: {String.Join(",", odd)} "); //String.Join是方法 用()
            Console.WriteLine($"偶數: {String.Join(",", even)}");










        }
    }
}
