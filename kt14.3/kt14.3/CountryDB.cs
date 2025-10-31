namespace CountryDatabase
{
    public class CountryDB
    {
        private Dictionary<string, string> _countryCapitals = new Dictionary<string, string>();
        private Dictionary<string, int> _countryPopulations = new Dictionary<string, int>();

        public void InitializeData()
        {
            AddCountry("Россия", "Москва", 146000000);
            AddCountry("США", "Вашингтон", 331000000);
            AddCountry("Китай", "Пекин", 1402000000);
            AddCountry("Германия", "Берлин", 83000000);
            AddCountry("Франция", "Париж", 67000000);
            AddCountry("Япония", "Токио", 126000000);
            AddCountry("Великобритания", "Лондон", 67000000);
            AddCountry("Канада", "Оттава", 38000000);
        }

        public void AddCountry(string country, string capital, int population)
        {
            _countryCapitals[country] = capital;
            _countryPopulations[country] = population;
        }

        public void DisplayCountryInfo(string country)
        {
            if (_countryCapitals.ContainsKey(country))
            {
                string capital = _countryCapitals[country];
                int population = _countryPopulations[country];

                Console.WriteLine($"\nСтрана: {country}");
                Console.WriteLine($"Столица: {capital}");
                Console.WriteLine($"Население: {population:N0} человек");
            }
            else
            {
                Console.WriteLine($"\nСтрана '{country}' не найдена.");
                Console.WriteLine("Доступные страны:");
                foreach (string availableCountry in _countryCapitals.Keys.OrderBy(k => k))
                {
                    Console.WriteLine($"- {availableCountry}");
                }
            }
        }
    }
}