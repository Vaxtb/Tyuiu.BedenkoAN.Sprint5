using Tyuiu.BedenkoAN.Sprint5.Task3.V13.Lib;

namespace Tyuiu.BedenkoAN.Sprint5.Task3.V13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            int x = 3;

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************\n");

            
            Console.WriteLine($"x = {x}");

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string res = ds.SaveToFileTextData(x);
            string y = "g";

            Console.WriteLine("Файл " + res + y);
            Console.WriteLine("Создан!");
            Console.ReadKey();

        }
    }
}
