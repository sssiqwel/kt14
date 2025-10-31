using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace WordFrequencyCounter
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                WordCounter counter = new WordCounter();

                // Используем встроенный текст вместо файла
                string text = @"Это тестовый текст для проверки программы подсчета частоты слов.
В этом тексте есть повторяющиеся слова: текст, слова, программа.
Программа должна правильно подсчитать сколько раз каждое слово встречается в тексте.
Текст текст текст - это слово повторяется несколько раз.";

                counter.ProcessText(text);
                counter.DisplayResults();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
            }

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }

    public class WordCounter
    {
        private Dictionary<string, int> wordFrequency = new Dictionary<string, int>();

        public void ProcessFile(string filePath)
        {
            if (!System.IO.File.Exists(filePath))
            {
                throw new System.IO.FileNotFoundException($"Файл {filePath} не найден.");
            }

            string text = System.IO.File.ReadAllText(filePath);
            ProcessText(text);
        }

        public void ProcessText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Текст пустой!");
                return;
            }

            text = text.ToLower();

            string[] words = Regex.Split(text, @"\W+")
                                 .Where(word => !string.IsNullOrEmpty(word))
                                 .ToArray();

            Console.WriteLine($"Найдено слов: {words.Length}");

            foreach (string word in words)
            {
                if (wordFrequency.ContainsKey(word))
                    wordFrequency[word]++;
                else
                    wordFrequency[word] = 1;
            }
        }

        public void DisplayResults()
        {
            if (wordFrequency.Count == 0)
            {
                Console.WriteLine("Нет данных для отображения.");
                return;
            }

            var sortedWords = wordFrequency.OrderByDescending(pair => pair.Value);

            Console.WriteLine("Частота встречаемости слов:");
            Console.WriteLine("Слово\t\tКоличество");
            Console.WriteLine(new string('-', 30));

            foreach (var pair in sortedWords)
            {
                Console.WriteLine($"{pair.Key,-15}\t{pair.Value}");
            }
        }
    }
}