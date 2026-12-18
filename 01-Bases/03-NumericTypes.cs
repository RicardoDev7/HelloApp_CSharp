partial class Program
{
    static void NumericTypes()
    {
        //Enteros
        int integerNumber = 32; //32 bits. Ver el máximo y mínimo con int.Max() y int.Min();

        //Decimales
        double decimalNumber = 3.1416d;
        decimal monetaryNumber = 5500.00m; //Mayor precision en manejo de decimales

        //Float
        float floatNumber = 2.61f; //Números decimales menos precisos con menor uso de memoria

        //Long
        long longNumber = 500_400_300_200_100L; //Números grandes mayores a int

        Console.WriteLine($"Variables Númericas" +
            $"\n\nInteger Number: {integerNumber}" +
            $"\nDouble Number: {decimalNumber}" +
            $"\nDecimal Number: {monetaryNumber}" +
            $"\nFloat Number: {floatNumber}" +
            $"\nLong Number: {longNumber}");
    }
}