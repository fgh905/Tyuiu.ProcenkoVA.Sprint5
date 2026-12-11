using System.IO;
using Tyuiu.ProcenkoVA.Sprint5.Task5.V3.Lib;

namespace Tyuiu.ProcenkoVA.Sprint5.Task5.V3.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedLoadFromDataFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask5V3.txt");
            File.WriteAllText(path, "10 -4 3.5 7 2.15 5");

            DataService ds = new DataService();
            double res = ds.LoadFromDataFile(path);
            double wait = 18;

            Assert.AreEqual(wait, res);
        }
    }
}