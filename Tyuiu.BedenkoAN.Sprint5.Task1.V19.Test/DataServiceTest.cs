namespace Tyuiu.BedenkoAN.Sprint5.Task1.V19.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = @"C:\Users\beden\source\repos\Tyuiu.BedenkoAN.Sprint5\Tyuiu.BedenkoAN.Sprint5.Task1.V19\bin\Debug\OutPutFileTask1.txt";

            FileInfo infofile = new FileInfo(path);
            bool fileexit = infofile.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileexit);
        }
    }
}
