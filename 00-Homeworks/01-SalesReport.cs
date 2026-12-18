partial class Program
{
    static void SalesReport()
    {
        string product = "Laptop";
        int quantitySold = 3;
        decimal unitPrice = 8999.99m;
        decimal totalAmnount = decimal.Round(unitPrice * quantitySold, 2, MidpointRounding.AwayFromZero);

        Console.WriteLine($"Ventas\n\n" +
            $"Producto vendido: {product}\n" +
            $"Precio unitario: {unitPrice:C}\n" +
            $"Unidad vendida: {quantitySold}\n" +
            $"Precio total: {totalAmnount:C}");
    }
}