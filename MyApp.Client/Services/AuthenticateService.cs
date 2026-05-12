using Blazored.LocalStorage;
using MyApp.Contract.Features.Auth;
using System.Net.Http.Headers;
using System.Net.Http.Json;

public class AuthenticationService
{
    private readonly HttpClient _http;
    private readonly ILocalStorageService _localStorage;

    public AuthenticationService(
        HttpClient http,
        ILocalStorageService localStorage)
    {
        _http = http;
        _localStorage = localStorage;
    }

    public async Task<bool> Login(string email, string password)
    {
        var response = await _http.PostAsJsonAsync(
            "auth/login",
            new LoginRequest
            {
                Email = email,
                Password = password
            });

        if (!response.IsSuccessStatusCode)
            return false;

        var data =
            await response.Content.ReadFromJsonAsync<AuthResponse>();

        if (data?.Token == null)
            return false;

        await _localStorage.SetItemAsync("token", data.Token);

        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                data.Token
            );

        return true;
    }

    public async Task LoadToken()
    {
        var token =
            await _localStorage.GetItemAsync<string>("token");

        if (!string.IsNullOrWhiteSpace(token))
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    token
                );
        }
    }

    public async Task Logout()
    {
        await _localStorage.RemoveItemAsync("token");

        _http.DefaultRequestHeaders.Authorization = null;
    }

    public async Task<bool> IsLoggedIn()
    {
        return await _localStorage.ContainKeyAsync("token");
    }
}