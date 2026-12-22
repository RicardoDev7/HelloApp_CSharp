using System.Globalization;

partial class Program
{
    static void DaysUntilNextBirthday()
    {
        /*
         * Crear un programa que solicite la fecha de nacimiento del usuario en el formato (dd/MM/yyyy)
         * El programa debe calcular cuantos días faltan para su siguiente cumpleaños teniendo en cuenta la fecha actual
         */

        Console.WriteLine("Ingrese su fecha de nacimiento (dd/MM/yyyy)");
        string? birthDate = Console.ReadLine();

        string validation = ValidateBirthDate(birthDate, out DateTime birthDateFormat);

        if (!string.IsNullOrWhiteSpace(validation)) Console.WriteLine($"Ocurrió un problema: {validation}");
        else CalculateNextBirthday(birthDateFormat);
    }

    private static string ValidateBirthDate(string? birthDate, out DateTime formatDateTime)
    {
        formatDateTime = DateTime.MinValue;
        if (string.IsNullOrWhiteSpace(birthDate)) return "Se requiere la fecha de nacimiento";
        string validFormat = "dd/MM/yyyy";
        bool isValid = DateTime.TryParseExact(birthDate, validFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out formatDateTime);
        return isValid ? string.Empty : "El formato ingresado no es válido";
    }

    private static void CalculateNextBirthday(DateTime birthDateFormat)
    {
        DateTime currentDate = DateTime.Now.Date;
        int year = CalculateYear(birthDateFormat, currentDate);
        DateTime nextBirthDay = new(year, birthDateFormat.Month, birthDateFormat.Day);
        TimeSpan difference = nextBirthDay.Date - currentDate;
        Console.WriteLine($"Faltan {difference.Days} días para tu próximo cumpleaños");
    }

    private static int CalculateYear(DateTime birthDateFormat, DateTime currentDate)
    {
        int birthDateMonth = birthDateFormat.Month;
        int birthDateDay = birthDateFormat.Day;

        int currentMonth = currentDate.Month;
        int currentDay = currentDate.Day;

        int currentYear = currentDate.Year;

        if (currentMonth > birthDateMonth) return currentYear += 1;
        if (currentMonth == birthDateMonth)
        {
            if (currentDay > birthDateDay) return currentYear += 1;
        }
        return currentYear;
    }
}