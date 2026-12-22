partial class Program
{
    static void HandleNullables()
    {
        //Esta variable no puede ser null
        string firstName = "Ricardo";

        //Esta variable puede ser null
        string? lastName = null;

        string? message = null;

        //Operador de Coalescencia nula: "??"
        //Operador nulable: "?"
        Console.WriteLine($"Nombres: {firstName}\n" +
            $"Apellidos: {lastName ?? "No especificado"}\n" +
            $"Longitud del mensaje: {message?.Length}");

    }
}