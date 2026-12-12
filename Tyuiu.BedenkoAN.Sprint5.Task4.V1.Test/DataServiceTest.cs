namespace Tyuiu.BedenkoAN.Sprint5.Task4.V1.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = @"C:\Users\beden\source\repos\Tyuiu.BedenkoAN.Sprint5\Tyuiu.BedenkoAN.Sprint5.Task4.V1\bin\Debug\InPutDataFileTask4V1.txt";
            FileInfo fileinfo = new FileInfo(path);
            bool fileexists = fileinfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileexists);

        }
    }
}
