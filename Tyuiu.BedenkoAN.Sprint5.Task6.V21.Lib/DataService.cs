using System.Runtime.CompilerServices;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.BedenkoAN.Sprint5.Task6.V21.Lib
{
    public class DataService : ISprint5Task6V21
    {
        public int LoadFromDataFile(string path)
        {
            int c = 0;
            using (StreamReader sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    for (int i = 0; i < line.Length - 1; i++)
                    {
                        
                        if (char.ToLower(line[i]) == 'т' && char.ToLower(line[i + 1]) == 'т')
                        {
                            c++;
                        }
                    }
                }
            }
            return c;
        }
    }
}
