namespace DataOperationsSystem
{
    public class Person
    {
        public int Id { get; }
        public string Name { get; }
        public int Age { get; }
        public string City { get; }

        public Person(int id, string name, int age, string city)
        {
            Id = id;
            Name = name;
            Age = age;
            City = city;
        }

        public override string ToString()
        {
            return $"Person: {Name}, Age: {Age}, City: {City}, ID: {Id}";
        }
    }
}
