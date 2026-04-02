using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
class ApiService
{
    private static readonly HttpClient client = new HttpClient();
    public async Task<string> GetAllProductsAsync()
    {
        return await client.GetStringAsync("https://fakestoreapi.com/products");
    }
    public async Task<string> GetProductByIdAsync(int id)
    {
        return await client.GetStringAsync($"https://fakestoreapi.com{id}");
    }
}
class Program
{
    static async Task Main()
    {
        ApiService api = new ApiService();
        while (true)
        {
            Console.WriteLine("\nМЕНЮ:");
            Console.WriteLine("1 - Просмотреть все товары");
            Console.WriteLine("2 - Просмотреть один товар по ID");
            Console.WriteLine("0 - Выход");
            string choice = Console.ReadLine();
            if (choice == "0") break;
            Task<string> apiTask = null;
            if (choice == "1")
            {
                apiTask = api.GetAllProductsAsync();
            }
            else if (choice == "2")
            {
                Console.Write("Введите ID товара: ");
                int id = int.Parse(Console.ReadLine());
                apiTask = api.GetProductByIdAsync(id);
            }
            if (apiTask != null)
            {
                while (!apiTask.IsCompleted)
                {
                    Console.Write("*");
                    Thread.Sleep(100);
                }
                try
                {
                    string result = await apiTask;
                    Console.WriteLine("\n\nИнформация о товаре:");
                    Console.WriteLine(result);
                }
                catch (Exception)
                {
                    Console.WriteLine("\nОшибка: Сервер API сейчас недоступен (Error 523).");
                }
            }
        }
    }
}