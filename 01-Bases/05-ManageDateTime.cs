partial class Program
{
    static void ManageDateTime()
    {
        //Obtener la fecha actual
        DateTime currentDate = DateTime.Now;

        //Hoy
        DateTime today = DateTime.Today;

        //Dia hace una semana
        DateTime nowWeekAgo = currentDate.AddDays(-7);

        //Fecha personalizada
        DateTime customDate = new(1994, 11, 2, 10, 30, 0);

        //Dia de la semana
        DayOfWeek dayOfWeek = currentDate.DayOfWeek;

        Console.WriteLine($"Manejo de fechas\n\n" +
            $"Fecha Actual: {currentDate}\n" +
            $"Día Actual: {today}\n" +
            $"Hace una semana: {nowWeekAgo}\n" +
            $"Fecha Personalizada: {customDate}\n" +
            $"Día de la semana: {dayOfWeek}\n");
    }
}