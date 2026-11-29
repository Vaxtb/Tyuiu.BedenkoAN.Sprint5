using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BedenkoAN.Sprint5.Task2.V15.Lib
{
    public class DataService : ISprint5Task2V15
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string path = Path.Combine(new string[] { Path.GetTempPath(), "OutPutFileTask2.csv" });
            FileInfo file = new FileInfo(path);
            bool fileexit = file.Exists;
            if (fileexit)
            {
                File.Delete(path);
            }
            for (int i = 0; i< matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i,j] %2 != 0)
                    {
                        matrix[i,j] = 0;
                    }
                }
            }
            string strm = "";
            for (int i = 0;i< matrix.GetLength(0); i++)
            {
                for (int j = 0;j < matrix.GetLength(1); j++)
                {
                    if (j != matrix.GetLength(1)-1)
                    {
                        strm = strm + matrix[i, j] + ";";

                    }
                    else
                    {
                        strm = strm + matrix[i, j];
                    }
                }
                if (i != matrix.GetLength(0))
                {
                    File.AppendAllText(path, strm + Environment.NewLine);

                }
                else { File.AppendAllText(path,strm); }
                strm = "";
            }
            return path;

        }
    }
}
