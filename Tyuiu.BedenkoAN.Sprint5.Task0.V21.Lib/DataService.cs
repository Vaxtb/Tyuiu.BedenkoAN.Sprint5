using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BedenkoAN.Sprint5.Task0.V21.Lib
{
    public class DataService : ISprint5Task0V21
    {
        public string SaveToFileTextData(int x)
        {
            string path = Path.Combine(new string[] { Path.GetTempPath(), "OutPutFileTask0.txt" });
            double z = Math.Round((x*x+1)/(Math.Sqrt(4*x*x-3)),3);
            File.WriteAllText(path, Convert.ToString(z));
            return path;
        }
    }
}
