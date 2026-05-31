using System;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

public class Client
{
    private const string ServerIp = "127.0.0.1";
    private const int ServerPort = 8888;

    public static void Main(string[] args)
    {
        Console.WriteLine("Клиент запущен. Введите данные продукта:");

        while (true)
        {
            var product = CreateProductFromInput();
            SendProductToServer(product);

            Console.Write("Добавить ещё один продукт? (y/n): ");
            if (Console.ReadLine()?.ToLower() != "y")
                break;
        }
    }

    private static Product CreateProductFromInput()
    {
        Console.Write("ID: ");
        int id = int.Parse(Console.ReadLine()!);

        Console.Write("Название: ");
        string name = Console.ReadLine()!;

        Console.Write("Цена: ");
        decimal price = decimal.Parse(Console.ReadLine()!);

        Console.Write("Описание: ");
        string? description = Console.ReadLine();

        return new Product
        {
            Id = id,
            Name = name,
            Price = price,
            Description = description
        };
    }

    private static void SendProductToServer(Product product)
    {
        try
        {
            using var client = new TcpClient(ServerIp, ServerPort);
            using var stream = client.GetStream();

            string json = JsonSerializer.Serialize(product);
            byte[] data = Encoding.UTF8.GetBytes(json);

            stream.Write(data, 0, data.Length);
            Console.WriteLine("Продукт отправлен на сервер");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка отправки: {ex.Message}");
        }
    }
}

