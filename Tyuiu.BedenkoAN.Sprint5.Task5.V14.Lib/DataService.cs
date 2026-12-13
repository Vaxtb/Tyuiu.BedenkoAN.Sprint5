using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.BedenkoAN.Sprint5.Task5.V14.Lib
{
    public class DataService : ISprint5Task5V14

    {
        public double LoadFromDataFile(string path)

        {
            double res = 0;
            double maxnum;
            using (StreamReader sr = new StreamReader(path))
            {
                
                string line;
                double max = Double.MinValue;
                while ((line = sr.ReadLine()) != null)

                {
                    string[] elements = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); 
                    
                    foreach (string element in elements)
                    {

                        if (double.TryParse(element.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double x))
                        {


                            if ((x % 1 == 0) && (x % 3 == 0))
                            {
                                if (x > max)
                                {
                                    max = x;
                                    

                                }

                            }
                        }
                    }
                    
                    
                }
                double factorial = 1;
                for (int i = 1; i <= max; i++)
                {
                    factorial = factorial * i;
                }
                return factorial;

            }

            
        }
    }
}
