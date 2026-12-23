namespace Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////Console.WriteLine("Hello, World!");

            //string input = Console.ReadLine();
            //int count = 0;
            //for (int i = 0; i < input.Length; i++)
            //{
            //    if (input[i] == 'a')
            //        count++;
            //}
            //Console.WriteLine(count);
            ////finds the count of 'a' symbol in the input


            //SayHiByCount();

            int count = FindSymbolCount("School", 'o');
            Console.WriteLine(count);
        }

        //static void SayHiByCount()
        //{
        //    string input=Console.ReadLine() ;
        //    int count=Convert.ToInt32(input);
        //    for(int i = 1; i <= count; i++)
        //    {
        //        Console.WriteLine("Hi");
        //    }
        //}

        static int FindSymbolCount(string text,char sym)
        {
            //burda char=='a' (meselen) yaza da bilerik, onda methodu cagiranda char gondermesek, default olaraq a-ni axtarir
            int count = 0;
            char search = char.ToLower(sym);
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == search || text[i] == char.ToUpper(search))
                    count++;
                
            }
            return count;
        }
    }
}
