ProcesarCompra("Guantes descartables", 50);
ProcesarCompra("Mascarillas quirúrgicas", 100);
ProcesarCompra("Alcohol en gel", 30);
ProcesarCompra("Jeringas descartables", 200);
ProcesarCompra("Gasas estériles", 80);

static void ProcesarCompra(string producto, int stock)
{
    Console.Write("Ingrese la cantidad de " + producto + " que desea comprar: ");

    bool esNumero = int.TryParse(Console.ReadLine(), out int cantidad);

    if (!esNumero)
    {
        Console.WriteLine("Por favor, ingrese un número válido.");
        return;
    }

    if (cantidad <= 0)
    {
        Console.WriteLine("La cantidad debe ser mayor que cero.");
        return;
    }

    Console.WriteLine(producto);

    if (cantidad <= stock)
    {
        Console.WriteLine("La cantidad solicitada está disponible en stock.");

        int stockRestante = stock - cantidad;

        Console.WriteLine("Stock restante de " + producto + ": " + stockRestante);
    }
    else
    {
        Console.WriteLine("Lo sentimos, no hay suficiente stock de " + producto + ".");
    }

    Console.WriteLine();
}
