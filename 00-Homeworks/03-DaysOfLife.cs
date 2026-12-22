partial class Program
{
    static void DaysOfLife()
    {
        DateTime birthDate = new(1994, 11, 2);
        DateTime currentDate = DateTime.Now;
        TimeSpan difference = currentDate.Date - birthDate.Date;

        Console.WriteLine($"Días de vida: {difference.Days}");
    }
}