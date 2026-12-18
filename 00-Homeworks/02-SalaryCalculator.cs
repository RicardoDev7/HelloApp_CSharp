partial class Program
{
    static void SalaryCalculator()
    {
        /*
         * Crear un programa que calcule el salario mensual de un trabajador.
         * El programa deberá solicitar el nombre, horas trabajadas y la tarifa por hora del trabajador
         * El programa debe calcular el monto y mostrar los resultados
         */

        Console.WriteLine("Escriba su nombre: ");
        string? name = Console.ReadLine();
        Console.WriteLine("Indique la cantidad de horas trabajadas: ");
        string? totalHours = Console.ReadLine();
        Console.WriteLine("Indique el monto por hora: ");
        string? amountPerHour = Console.ReadLine();

        string validate = ValidateData(name, totalHours, amountPerHour);

        if (string.IsNullOrWhiteSpace(validate)) CalculateSalary(name!, totalHours!, amountPerHour!);
        else Console.WriteLine($"Ocurrió un problema: {validate}");
    }

    private static string ValidateData(string? name, string? totalHours, string? amountPerHour)
    {
        if (string.IsNullOrWhiteSpace(name)) return "Se requiere el nombre el trabajador";
        if (!decimal.TryParse(totalHours, out decimal _)) return "El valor ingresado no es un número válido";
        if (!decimal.TryParse(amountPerHour, out decimal _)) return "El valor ingresado no es un número válido";
        return string.Empty;
    }

    private static void CalculateSalary(string name, string totalHours, string amountPerHour)
    {
        decimal hours = decimal.Parse(totalHours);
        decimal amount = decimal.Parse(amountPerHour);
        decimal totalAmount = decimal.Round(hours * amount, 2, MidpointRounding.AwayFromZero);
        Console.WriteLine($"Calculadora de salario\n\n" +
            $"Ingrese su nombre: {name}\n" +
            $"Ingrese el número de horas trabajadas: {hours}\n" +
            $"Ingrese el salario por hora: {amount}\n" +
            $"El salario para {name} es de: {totalAmount:C}");
    }
}