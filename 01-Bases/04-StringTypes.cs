partial class Program
{
    static void StringTypes()
    {
        //String
        string name = "Ricardo";
        string lastName = "Metzger";
        string fullName = $"{name} {lastName}"; //Interpolación

        //Métodos
        Console.WriteLine($"Cantidad de caracteres del nombre completo: {fullName.Length} palabras\n");
        Console.WriteLine($"Convertir a mayúsculas: {fullName.ToUpper()}\n");
        Console.WriteLine($"Convertir a minúsculas: {fullName.ToLower()}\n");

        Console.WriteLine($"Variables String" +
            $"\n\nNombres: {name}" +
            $"\nApellidos: {lastName}" +
            $"\nNombre Completo: {fullName}");
    }
}