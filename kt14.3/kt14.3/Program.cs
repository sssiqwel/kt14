using CountryDatabase;

var database = new CountryDB();
database.InitializeData();

Console.WriteLine("База данных стран");
Console.WriteLine("==================");

while (true)
{
    Console.Write("\nВведите название страны (или 'exit' для выхода): ");
    string country = Console.ReadLine() ?? "";

    if (country.ToLower() == "exit")
        break;

    database.DisplayCountryInfo(country);
}