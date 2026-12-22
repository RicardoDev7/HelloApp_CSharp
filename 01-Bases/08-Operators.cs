partial class Program
{
    static void Operators()
    {
        int number = 15;
        bool isEven = number % 2 == 0;
        bool isGreaterThanTen = number > 10;

        int age = 32;
        string category = age > 18 ? "Mayor de edad" : "Menor de edad";

        Console.WriteLine($"***** Operadores *****\n\n" +
            $"Número evaluado: {number}\n" +
            $"Número es par: {isEven}\n" +
            $"Número es mayor a 10: {isGreaterThanTen}\n" +
            $"La persona es: {category} y tiene {age} años");
    }
}