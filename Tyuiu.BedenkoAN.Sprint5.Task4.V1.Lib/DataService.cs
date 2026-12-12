using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
namespace Tyuiu.BedenkoAN.Sprint5.Task4.V1.Lib
{
    public class DataService : ISprint5Task4V1
    {
        public double LoadFromDataFile(string path)
        {

            string strX = File.ReadAllText(path).Trim();

            
            double x = Convert.ToDouble(strX.Replace(',', '.'), CultureInfo.InvariantCulture);

            double res = Math.Round(1.0 / (Math.Cos(x) + x) - 4.12 * x, 3);

            return res;



        }
    }
}
