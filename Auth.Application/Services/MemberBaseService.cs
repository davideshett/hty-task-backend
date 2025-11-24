using System.Net.Http.Headers;
using System.Text;
using Auth.Domain.Contract;
using Microsoft.Extensions.Configuration;

namespace Auth.Application.Services;

public class MemberBaseService: IMemberBaseService
{
    private readonly string _apiKey;

    public MemberBaseService(IConfiguration configuration)
    {
        _apiKey = configuration["Memberbase:ApiKey"];
    }
    public async Task<string> CreateMemberAsync(AddContactDto model)
    {
        var url = "https://demo-log.memberbase-sandbox.com/api/v1/contacts";

        var payload = new 
        {
            fullName = model.FullName,
            surname = model.Surname,
            firstName = model.FirstName,
            emailAddress = model.EmailAddress,
        };
        var json = System.Text.Json.JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        using var httpClient = new HttpClient();

        // Add bearer token
        httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _apiKey);

        try
        {
            Console.WriteLine("Sending POST request...");

            var response = await httpClient.PostAsync(url, content);

            var responseBody = await response.Content.ReadAsStringAsync();

            Console.WriteLine($"Status Code: {response.StatusCode}");
            Console.WriteLine("Response Body:");
            Console.WriteLine(responseBody);
            return responseBody;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error occurred:");
            Console.WriteLine(ex.Message);
            return $"Error: {ex.Message}";
        }
    }
}