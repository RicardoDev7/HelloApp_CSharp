partial class Program
{
    static void Arrays()
    {
        int[] numbers = [2, 7, 11, 1994, 2000, 10, 9, 2023];

        Console.WriteLine($"Arreglos\n\n" +
            $"Arreglos númericos: {numbers}\n" +
            $"Primer elemento: {numbers[0]}\n" +
            $"Último elemento: {numbers[^1]}\n" +
            $"Cantidad de elementos: {numbers.Length}");
    }
}