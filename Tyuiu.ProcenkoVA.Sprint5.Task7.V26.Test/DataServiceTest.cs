using System.IO;
using Tyuiu.ProcenkoVA.Sprint5.Task7.V26.Lib;

namespace Tyuiu.ProcenkoVA.Sprint5.Task7.V26.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedLoadDataAndSave()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask7V26.txt");
            File.WriteAllText(path, "Привет, Hello world! Это test.");

            DataService ds = new DataService();
            string pathSaveFile = ds.LoadDataAndSave(path);

            FileInfo fileInfo = new FileInfo(pathSaveFile);
            bool fileExists = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExists);
        }
    }
}