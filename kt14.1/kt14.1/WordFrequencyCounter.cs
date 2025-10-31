using System.Text.RegularExpressions;
using WordFrequencyCounter.Interfaces;

namespace WordFrequencyCounter.Services
{
    public class WordFrequencyCounter : IWordFrequencyCounter
    {
        private Dictionary<string, int> _wordFrequency = new Dictionary<string, int>();

        public void ProcessFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Файл {filePath} не найден.");
            }

            string text = File.ReadAllText(filePath).ToLower();

            string[] words = Regex.Split(text, @"\W+")
                                 .Where(word => !string.IsNullOrEmpty(word))
                                 .ToArray();

            foreach (string word in words)
            {
                if (_wordFrequency.ContainsKey(word))
                    _wordFrequency[word]++;
                else
                    _wordFrequency[word] = 1;
            }
        }

        public void DisplayResults()
        {
            if (_wordFrequency.Count == 0)
            {
                Console.WriteLine("Нет данных для отображения.");
                return;
            }

            var sortedWords = _wordFrequency.OrderByDescending(pair => pair.Value);

            Console.WriteLine("Частота встречаемости слов:");
            Console.WriteLine("Слово\t\tКоличество");
            Console.WriteLine(new string('-', 30));

            foreach (var pair in sortedWords)
            {
                Console.WriteLine($"{pair.Key,-15}\t{pair.Value}");
            }
        }

        public Dictionary<string, int> GetWordFrequency()
        {
            return new Dictionary<string, int>(_wordFrequency);
        }
    }
}