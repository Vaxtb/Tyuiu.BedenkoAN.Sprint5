using System.Data;
using System.Numerics;
using Tyuiu.BedenkoAN.Sprint5.Task2.V15.Lib;

namespace Tyuiu.BedenkoAN.Sprint5.Task2.V15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            
            
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");
            int[,] matrix = { { 6, 1, 7 }, { 1, 8, 5 }, { 6, 6, 4 } };
            int rows = matrix.GetUpperBound(0)+1;
            int colomus = matrix.Length/rows;

            for (int i = 0;i<rows;i++)
            {
                for (int j = 0;j<colomus;j++)
                {
                    Console.Write($"{matrix[i, j]} \t");

                }
                Console.WriteLine();
            }

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            string res = ds.SaveToFileTextData(matrix);
           


            Console.WriteLine("Файл " + res);
            Console.WriteLine("Создан!");
            Console.ReadKey();
        }
    }
    
}
