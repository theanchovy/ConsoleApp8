using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

public class Server
{
    private static List<Product> products = new List<Product>();
    private static TcpListener listener;

    public static void Main(string[] args)
    {
        Console.WriteLine("Запуск сервера...");
        listener = new TcpListener(IPAddress.Any, 8888);
        listener.Start();
        Console.WriteLine("Сервер запущен и слушает порт 8888");

        while (true)
        {
            var client = listener.AcceptTcpClient();
            HandleClient(client);
        }
    }

    private static void HandleClient(TcpClient client)
    {
        try
        {
            using (client)
            using (var stream = client.GetStream())
            {
                var buffer = new byte[4096];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                string json = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                var product = JsonSerializer.Deserialize<Product>(json);
                if (product != null)
                {
                    products.Add(product);
                    Console.WriteLine($"Добавлен продукт: {product.Name}, Цена: {product.Price}");
                    Console.WriteLine($"Всего продуктов в списке: {products.Count}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при обработке клиента: {ex.Message}");
        }
    }
}
