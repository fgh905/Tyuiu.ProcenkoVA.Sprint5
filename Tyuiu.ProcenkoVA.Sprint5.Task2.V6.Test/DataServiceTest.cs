using System.IO;
using Tyuiu.ProcenkoVA.Sprint5.Task2.V6.Lib;

namespace Tyuiu.ProcenkoVA.Sprint5.Task2.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[3, 3] { { -2, 1, 8 },
                                            { -4, -7, 8 },
                                            { 6, 5, 5 } };

            string path = ds.SaveToFileTextData(matrix);

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExists);
        }
    }
}