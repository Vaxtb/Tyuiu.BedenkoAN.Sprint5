using Tyuiu.BedenkoAN.Sprint5.Task7.V7.Lib;

namespace Tyuiu.BedenkoAN.Sprint5.Task7.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            string path = @"C:\DataSprint5\InPutDataFileTask7V7.txt";
            

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(true, fileExists);
            
        }
    }
}
