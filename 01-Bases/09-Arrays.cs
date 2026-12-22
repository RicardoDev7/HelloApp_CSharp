partial class Program
{
    static void Arrays()
    {
        int[] numbers = [2, 7, 11, 1994, 2000, 10, 9, 2023];

        int[] firstThree = numbers[..3];
        int[] lastThree = numbers[(numbers.Length - 3)..];

        Console.WriteLine($"Arreglos\n\n" +
            $"Arreglos númericos: {numbers}\n" +
            $"Primer elemento: {numbers[0]}\n" +
            $"Último elemento: {numbers[^1]}\n" +
            $"Cantidad de elementos: {numbers.Length}\n");

        Console.WriteLine("Primeros 3 elementos\n");
        foreach (int number in firstThree)
        {
            Console.WriteLine($"{number}\n");
        }

        Console.WriteLine("Últimos 3 elementos\n");
        foreach (int number in lastThree)
        {
            Console.WriteLine($"{number}\n");
        }
    }
}