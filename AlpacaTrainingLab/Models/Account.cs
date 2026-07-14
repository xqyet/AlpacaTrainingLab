using System.Text.Json.Serialization;

namespace AlpacaTrainingLab.Models;

public sealed class Account
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    [JsonPropertyName("cash")]
    public string? Cash { get; init; }

    [JsonPropertyName("buying_power")]
    public string? BuyingPower { get; init; }

    [JsonPropertyName("portfolio_value")]
    public string? PortfolioValue { get; init; }

    [JsonPropertyName("equity")]
    public string? Equity { get; init; }

    [JsonPropertyName("trading_blocked")]
    public bool TradingBlocked { get; init; }

    [JsonPropertyName("account_blocked")]
    public bool AccountBlocked { get; init; }
}