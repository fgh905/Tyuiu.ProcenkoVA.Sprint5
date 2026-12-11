using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.ProcenkoVA.Sprint5.Task6.V9.Lib
{
    public class DataService : ISprint5Task6V9
    {
        public int LoadFromDataFile(string path)
        {
            int count = 0;
            string text = File.ReadAllText(path);
            char[] separators = new char[] { ' ', ',', '.', '!', '?', ';', ':', '\n', '\r', '\t' };
            string[] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            foreach (string word in words)
            {
                if (word.Length == 3)
                {
                    count++;
                }
            }

            return count;
        }
    }
}