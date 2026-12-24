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

        CreateMainMenu(out string? selectedOption);
        string validate = ValidateOption(selectedOption, out int option);
        if (!string.IsNullOrWhiteSpace(validate)) Console.WriteLine($"Error: {validate}");
        if (option == 1) ShowInventory();
        else EndInventory();

        //string validate = ValidateInputs(products, stock, selectedProduct, selectedQuantity, out int indexProduct);

        //if (!string.IsNullOrWhiteSpace(validate)) Console.WriteLine($"***** Error *****\n\n" +
        //    $"{validate}");

        //decimal currentPrice = prices[indexProduct];

        //Console.WriteLine($"Compra exitosa\n\n" +
        //    $"Producto seleccionado: {products[indexProduct]}\n" +
        //    $"Cantidad requerida: {stock[indexProduct]}\n" +
        //    $"Precio Unitario: {currentPrice}\n" +
        //    $"Total a pagar: {currentPrice * int.Parse(selectedQuantity!)}");

    }

    static void CreateMainMenu(out string? selectedOption)
    {
        Console.WriteLine($"1. Comprar Producto\n" +
            $"2. Salir\n\n" +
            $"Ingrese una opción:");
        selectedOption = Console.ReadLine();
    }
    static string ValidateOption(string? selectedOption, out int option)
    {
        option = -1;
        if (string.IsNullOrWhiteSpace(selectedOption)) return "Se requiere la selección de una opción";
        bool isValid = int.TryParse(selectedOption, System.Globalization.NumberStyles.Integer, null, out option);
        if (!isValid) return "El valor ingresado no es un número";
        int[] optionValid = [1, 2];
        return optionValid.Contains(option) ? string.Empty : "La opción ingresada no es válida";
    }
    static void ShowInventory()
    {
        string[] products = ["Laptop", "Mouse", "Teclado", "Monitor", "Impresora"];
        int[] stockProducts = [10, 25, 15, 8, 5];
        decimal[] priceProducts = [750.50m, 20.50m, 45.00m, 200.99m, 150.00m];
        ShowProducts(products, stockProducts, priceProducts, out Tuple<string?, string?> productSelected);
        string validate = ValidateInputs(products, stockProducts, productSelected, out int indexProductSelected);
    }
    static void ShowProducts(string[] products, int[] stockProducts, decimal[] priceProducts, out Tuple<string?, string?> productSelected)
    {
        Console.WriteLine($"Inventario de Productos:\n" +
            $"-----------------------------------------\n" +
            $"{ShowEachProduct(products, stockProducts, priceProducts)}");
        Console.WriteLine("Ingrese el producto que desea comprar:");
        string? product = Console.ReadLine();
        Console.WriteLine("Ingrese la cantidad que desea comprar:");
        string? quantity = Console.ReadLine();
        productSelected = new(product, quantity);
    }
    static string ShowEachProduct(string[] products, int[] stockProducts, decimal[] priceProducts)
    {
        string message = "";
        for (int i = 0; i < products.Length; i++)
        {
            message += $"Producto: {products[i]} - Stock: {stockProducts[i]} - Precio: {priceProducts[i]:C}\n";
        }
        return message;
    }
    private static string ValidateInputs(string[] products, int[] stockProducts, Tuple<string?, string?> productSelected, out int indexProduct)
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



    static void EndInventory()
    {
        Console.WriteLine("Se cerró el inventario!");
    }


    
}