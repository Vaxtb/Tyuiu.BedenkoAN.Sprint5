using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BedenkoAN.Sprint5.Task3.V13.Lib
{
    public class DataService : ISprint5Task3V13
    {
        public string SaveToFileTextData(int x)
        {
            string path = Path.Combine(new string[] { Path.GetTempPath(), "OutPutFileTask3.bin" });
            FileInfo fileInfo = new FileInfo(path);
            bool fileexit = fileInfo.Exists;
            double xy = x;

            double y;
            y = Math.Round(xy / (xy * xy * xy + 2), 3);
            using (BinaryWriter writer = new BinaryWriter(File.Open(path, FileMode.Create), Encoding.UTF8))
            {
                writer.Write(BitConverter.GetBytes(y));


            }
            return path;
            

        }
    }
}
