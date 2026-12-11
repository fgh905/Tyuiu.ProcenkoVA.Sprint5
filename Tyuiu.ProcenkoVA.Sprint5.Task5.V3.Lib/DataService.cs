using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.ProcenkoVA.Sprint5.Task5.V3.Lib
{
    public class DataService : ISprint5Task5V3
    {
        public double LoadFromDataFile(string path)
        {
            double sum = 0;
            string text = File.ReadAllText(path);
            string[] tokens = text.Split(new char[] { ' ', '\n', '\r', '\t', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string token in tokens)
            {
                string cleanToken = token.Trim().Replace(',', '.');
                if (double.TryParse(cleanToken, NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
                {
                    if (number % 1 == 0)
                    {
                        sum += number;
                    }
                }
            }

            return Math.Round(sum, 3);
        }
    }
}