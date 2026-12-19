using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms;

/// <summary>Stores the authenticated user's token and role for this app session.</summary>
public static class SessionManager
{
    public static string JwtToken { get; private set; } = string.Empty;
    public static string CurrentRole { get; private set; } = string.Empty;
    public static string CurrentUsername { get; private set; } = string.Empty;
    public static string CurrentFullName { get; private set; } = string.Empty;

    internal static void SetSession(string token, string role, string username, string fullName)
    {
        JwtToken = token;
        CurrentRole = role;
        CurrentUsername = username;
        CurrentFullName = fullName;
    }

    public static void Clear()
    {
        JwtToken = string.Empty;
        CurrentRole = string.Empty;
        CurrentUsername = string.Empty;
        CurrentFullName = string.Empty;
    }
}

/// <summary>Provides login and authenticated HTTP clients for the WinForms forms.</summary>
public static class ApiClientService
{
    public const string ApiBaseAddress = "https://localhost:7075/api/";
    private static readonly HttpClient LoginClient = new() { BaseAddress = new Uri(ApiBaseAddress) };

    public static async Task<bool> LoginAsync(string username, string password)
    {
        using var response = await LoginClient.PostAsJsonAsync("auth/login", new
        {
            Username = username,
            Password = password
        });

        if (!response.IsSuccessStatusCode)
            return false;

        await using var body = await response.Content.ReadAsStreamAsync();
        using var document = await JsonDocument.ParseAsync(body);
        var token = document.RootElement.GetProperty("token").GetString();
        var role = document.RootElement.GetProperty("role").GetString();

        if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(role))
            return false;

        SessionManager.SetSession(token, role, document.RootElement.GetProperty("username").GetString() ?? username,
            document.RootElement.GetProperty("fullName").GetString() ?? username);
        return true;
    }

    public static HttpClient CreateAuthenticatedClient()
    {
        if (string.IsNullOrWhiteSpace(SessionManager.JwtToken))
            throw new InvalidOperationException("Vui lòng đăng nhập trước khi gọi API.");

        var client = new HttpClient { BaseAddress = new Uri(ApiBaseAddress) };
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
        return client;
    }

    public static async Task<string> GetDataWithTokenAsync(string endpoint)
    {
        using var client = CreateAuthenticatedClient();
        using var response = await client.GetAsync(endpoint);
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadAsStringAsync();

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            throw new UnauthorizedAccessException("Phiên làm việc hết hạn hoặc chưa đăng nhập.");
        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            throw new UnauthorizedAccessException("Tài khoản không có quyền thực hiện thao tác này.");

        throw new HttpRequestException($"Gọi API thất bại: {(int)response.StatusCode} {response.ReasonPhrase}");
    }
}
