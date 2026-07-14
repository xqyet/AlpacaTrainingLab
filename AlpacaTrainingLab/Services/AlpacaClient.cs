using System.Net.Http.Json;
using AlpacaTrainingLab.Models;

namespace AlpacaTrainingLab.Services;

public sealed class AlpacaClient : IDisposable
{
    private readonly HttpClient _httpClient;

    public AlpacaClient(
        string baseUrl,
        string keyId,
        string secretKey)
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl)
        };

        _httpClient.DefaultRequestHeaders.Add(
            "APCA-API-KEY-ID",
            keyId);

        _httpClient.DefaultRequestHeaders.Add(
            "APCA-API-SECRET-KEY",
            secretKey);
    }

    public async Task<Account> GetAccountAsync()
    {
        using HttpResponseMessage response =
            await _httpClient.GetAsync("/v2/account");

        string responseBody =
            await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Alpaca returned {(int)response.StatusCode} " +
                $"{response.ReasonPhrase}.{Environment.NewLine}" +
                responseBody);
        }

        Account? account =
            await response.Content.ReadFromJsonAsync<Account>();

        return account
            ?? throw new InvalidOperationException(
                "Alpaca returned an empty account response.");
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }
}