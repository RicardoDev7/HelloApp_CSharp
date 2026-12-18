using System.Numerics;

partial class Program
{
    static void DataTypes()
    {
        // Tipos númericos

        int integer = 42;
        int negativeInteger = -5;
        double decimalNumber = 3.1416;

        // Tipos booleanos
        bool isTrue = true;
        bool isFalse = false;

        //Tipos texto
        char character = 'r';
        string text = "Ricardo Metzger";

        Console.WriteLine($"Tipos de datos" +
            $"\n\nTipos númericos\nEntero: {integer}\nEntero negativo: {negativeInteger}\nDecimal: {decimalNumber}" +
            $"\n\nTipos booleanos\nTrue valor: {isTrue}\nFalse valor: {isFalse}" +
            $"\n\nTipos texto\nCharacter: {character}\nTexto: {text}");
    }
}