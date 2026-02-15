using System.Text.Json;
using WebApiLab.Console.Models;

HttpClient client = new HttpClient();
client.BaseAddress = new Uri("http://localhost:5200");

// HttpResponseMessage res = await client.GetAsync("/people");
HttpResponseMessage res = await client.GetAsync("/api/People");


if (res.IsSuccessStatusCode)
{
    string jsonResponse = await res.Content.ReadAsStringAsync();
    var people = JsonSerializer.Deserialize<List<Person>>(
        jsonResponse,
        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
    );

    foreach (var person in people)
    {
        Console.WriteLine($"{person.Name} speaks {person.Language}");
    }
}
else
{
    Console.WriteLine($"Error: {res.StatusCode}");
    Console.WriteLine(await res.Content.ReadAsStringAsync());
}