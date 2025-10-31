namespace WordFrequencyCounter.Interfaces
{
    public interface IWordFrequencyCounter
    {
        void ProcessFile(string filePath);
        void DisplayResults();
        Dictionary<string, int> GetWordFrequency();
    }
}