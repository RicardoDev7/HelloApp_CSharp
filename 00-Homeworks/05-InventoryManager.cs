partial class Program
{
    static void InventoryManager()
    {
        /*
         * Ejercicio
         * Mostrar el inventario actualizado después de cada compra
         * Crear un menú con las opciones de:
         *  1. Comprar Productos
         *  2. Salir
         */

        string[] products = ["Laptop", "Mouse", "Teclado", "Monitor", "Impresora"];
        int[] stock = [10, 25, 15, 8, 5];
        decimal[] prices = [750.50m, 20.50m, 45.00m, 200.99m, 150.00m];

        Console.WriteLine($"*****Inventario de Productos*****\n\n" +
            $"Productos: \n" +
            $"{GetProducts(products, stock, prices)}\n");

        Console.WriteLine($"Ingrese el producto que desee comprar");
        string? selectedProduct = Console.ReadLine();

        Console.WriteLine("Ingrese la cantidad que desee comprar");
        string? selectedQuantity = Console.ReadLine();

        string validate = ValidateInputs(products, stock, selectedProduct, selectedQuantity, out int indexProduct);

        if (!string.IsNullOrWhiteSpace(validate)) Console.WriteLine($"***** Error *****\n\n" +
            $"{validate}");

        decimal currentPrice = prices[indexProduct];

        Console.WriteLine($"Compra exitosa\n\n" +
            $"Producto seleccionado: {products[indexProduct]}\n" +
            $"Cantidad requerida: {stock[indexProduct]}\n" +
            $"Precio Unitario: {currentPrice}\n" +
            $"Total a pagar: {currentPrice * int.Parse(selectedQuantity!)}");

    }

    static string GetProducts(string[] products, int[] stock, decimal[] prices)
    {
        string message = "";
        for (int i = 0; i < products.Length; i++)
        {
            message += $"Producto: {products[i]} - Stock: {stock[i]} - Precio: {prices[i]}\n";
        }
        return message;
    }

    private static string ValidateInputs(string[] products, int[] stock, string? selectedProduct, string? selectedQuantity, out int indexProduct)
    {
        indexProduct = -1;
        if (string.IsNullOrWhiteSpace(selectedProduct)) return "Se requiere seleccionar un producto";
        if (string.IsNullOrWhiteSpace(selectedQuantity)) return "Se requiere ingresar la cantidad de productos";
        if (!products.Contains(selectedProduct)) return "El producto seleccionado no se encuentra en la lista";
        indexProduct = products.IndexOf(selectedProduct);
        bool isValidStock = int.TryParse(selectedQuantity, null, out int numberStock);
        if (!isValidStock) return "El valor ingresado como cantidad no es un número válido";
        int currentStock = stock[indexProduct];
        if (numberStock > currentStock) return "La cantidad ingresada sobrepasa el stock del producto";
        return string.Empty;
    }
}