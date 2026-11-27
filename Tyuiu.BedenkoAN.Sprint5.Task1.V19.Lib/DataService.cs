using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BedenkoAN.Sprint5.Task1.V19.Lib
{
    public class DataService : ISprint5Task1V19
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(new string[] { Path.GetTempPath(), "OutPutFileTask1.txt" });
            FileInfo fileInfo = new FileInfo(path);
            bool fileexit = fileInfo.Exists;
            if (fileexit)
            {
                File.Delete(path);

            }
            double y;
            string strY;
            for (int i = startValue; i<=stopValue; i++)
            {
                y = Math.Sin(i)+2/(3*i+0.5)-2*Math.Cos(i)*2*i;
                y = Math.Round(y, 2);

                if ((3*i+0.5) == 0)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Round(Math.Sin(i) + 2 / (3 * i + 0.5) - 2 * Math.Cos(i) * 2 * i, 2);
                    
                }
                strY = Convert.ToString(y);
                if (i!=stopValue)
                {

                    File.AppendAllText(path, strY + Environment.NewLine);

                }
                else
                {
                    File.AppendAllText(path, strY);

                }
            }
            return path;



        }
    }
}
