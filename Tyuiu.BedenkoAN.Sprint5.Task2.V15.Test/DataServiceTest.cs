namespace Tyuiu.BedenkoAN.Sprint5.Task2.V15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = @"C:\Users\beden\source\repos\Tyuiu.BedenkoAN.Sprint5\Tyuiu.BedenkoAN.Sprint5.Task2.V15\bin\Debug\OutPutFileTask2.csv";
            FileInfo v = new FileInfo(path);
            bool flex = v.Exists;
            bool wait = true;
            Assert.AreEqual(wait, flex);


        }
    }
}
