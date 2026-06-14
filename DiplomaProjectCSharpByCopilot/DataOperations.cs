using System.Collections.Generic;
using System.Linq;

namespace DataOperationsSystem
{
    public static class DataOperations
    {
        // Wyszukiwanie osoby po ID
        public static Person FindById(List<Person> people, int id)
        {
            return people.FirstOrDefault(p => p.Id == id);
        }

        // Filtrowanie po mieście
        public static List<Person> FilterByCity(List<Person> people, string city)
        {
            return people
                .Where(p => p.City.Equals(city, System.StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Sortowanie po wieku rosnąco
        public static List<Person> SortByAge(List<Person> people)
        {
            return people
                .OrderBy(p => p.Age)
                .ToList();
        }

        // Sortowanie po nazwie alfabetycznie
        public static List<Person> SortByName(List<Person> people)
        {
            return people
                .OrderBy(p => p.Name)
                .ToList();
        }
    }
}
