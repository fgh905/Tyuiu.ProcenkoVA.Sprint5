using System.IO;
using Tyuiu.ProcenkoVA.Sprint5.Task6.V9.Lib;

namespace Tyuiu.ProcenkoVA.Sprint5.Task6.V9.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedLoadFromDataFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask6V9.txt");
            File.WriteAllText(path, "The cat and dog run fast");

            DataService ds = new DataService();
            int res = ds.LoadFromDataFile(path);
            int wait = 4;

            Assert.AreEqual(wait, res);
        }
    }
}