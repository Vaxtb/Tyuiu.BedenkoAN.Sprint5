using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BedenkoAN.Sprint5.Task7.V7.Lib
{
    public class DataService : ISprint5Task7V7
    {
        public string LoadDataAndSave(string path)
        {
            string newc = "";

            using (StreamReader sr = new StreamReader(path))
            {
                
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    foreach (char c in line)
                    {
                        if (!(c>='А' && c <= 'Я')&& c!='Ё')
                        {
                            newc += c;
                        }
                    }
                    newc += "\n";
                }
            }
            string outPath = Path.Combine(Path.GetTempPath(), "OutPutFileTask7V7.txt");
            File.WriteAllText(outPath, newc.TrimEnd());
            return outPath;
        }

       
    }
}
