using NiniCRM2;

public class Program
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("--- Демонстрация работы CrmService (Singleton) ---");

        var crmService = CrmService.Instance;

        Console.WriteLine("\n--- Текущий список клиентов (загружен из файла) ---");
        var clients = crmService.GetAllClients();
        PrintCollection(clients);

        Console.WriteLine("\n--- Добавляем нового клиента через сервис ---");
        await crmService.AddClientAsync("ООО 'Рога и Копыта'", "sales@horns-hooves.com");

        clients = crmService.GetAllClients();
        PrintCollection(clients);

        Console.WriteLine("\n--- Проверяем, что сервис - это Одиночка ---");
        var anotherCrmService = CrmService.Instance;
        Console.WriteLine($"object.ReferenceEquals(crmService, anotherCrmService) -> {object.ReferenceEquals(crmService, anotherCrmService)}");

        Console.ReadLine();
    }

    public static void PrintCollection<T>(List<T> items)
    {
        if (!items.Any())
        {
            Console.WriteLine("Список пуст.");
            return;
        }
        foreach (var item in items)
        {
            Console.WriteLine(item);
        }
    }
}