using Tyuiu.BedenkoAN.Sprint5.Task5.V14.Lib;
namespace Tyuiu.BedenkoAN.Sprint5.Task5.V14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("*****************************************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                                                  *");
            Console.WriteLine("*****************************************************************************************************");

            string path = @"C:\DataSprint5\InPutDataFileTask5V14.txt";
            Console.WriteLine("Данные находятся в файле: " + path);

            Console.WriteLine("*****************************************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                                                        *");
            Console.WriteLine("*****************************************************************************************************");

            double res = ds.LoadFromDataFile(path);
            Console.WriteLine("Сумма четных элементов файла = " + res);
            Console.ReadKey();
        }
    }
}
