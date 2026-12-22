partial class Program
{
    static void TypeDifference()
    {
        int x = 5;
        int y = x;
        y = 15;

        Console.WriteLine($"Tipos de datos Valor\n\n" +
            $"x: {x}\n" +
            $"y: {y}");

        Person person = new() { Name = "Ricardo" };
        Person person1 = person;
        person1.Name = "Valeria";

        Console.WriteLine($"Tipos de datos Referencia\n\n" +
            $"Person: {person.Name}\n" +
            $"Person 1: {person1.Name}");
    }
}

class Person
{
    public string Name { get; set; } = string.Empty;
}