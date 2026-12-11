using System.IO;
using Tyuiu.ProcenkoVA.Sprint5.Task4.V26.Lib;

namespace Tyuiu.ProcenkoVA.Sprint5.Task4.V26.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedLoadFromDataFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask4V26.txt");
            File.WriteAllText(path, "2");

            DataService ds = new DataService();
            double res = ds.LoadFromDataFile(path);
            double wait = -3.707;

            Assert.AreEqual(wait, res);
        }
    }
}