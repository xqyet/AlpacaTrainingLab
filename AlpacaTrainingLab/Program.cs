using System.Globalization;
using AlpacaTrainingLab.Services;
using DotNetEnv;

Env.TraversePath().Load();

string? keyId =
    Environment.GetEnvironmentVariable("ALPACA_KEY_ID");

string? secretKey =
    Environment.GetEnvironmentVariable("ALPACA_SECRET_KEY");

string baseUrl =
    Environment.GetEnvironmentVariable("ALPACA_BASE_URL")
    ?? "https://paper-api.alpaca.markets";

if (string.IsNullOrWhiteSpace(keyId) ||
    string.IsNullOrWhiteSpace(secretKey))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Alpaca credentials were not found.");
    Console.ResetColor();

    Console.WriteLine(
        "Confirm that ALPACA_KEY_ID and " +
        "ALPACA_SECRET_KEY exist in your .env file.");

    return;
}

try
{
    using var alpacaClient =
        new AlpacaClient(baseUrl, keyId, secretKey);

    Console.WriteLine("==============================");
    Console.WriteLine("      Alpaca Training Lab");
    Console.WriteLine("==============================");
    Console.WriteLine();
    Console.WriteLine("Connecting to Alpaca Paper Trading...");
    Console.WriteLine();

    var account = await alpacaClient.GetAccountAsync();

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Connected successfully!");
    Console.ResetColor();

    Console.WriteLine();
    Console.WriteLine($"Account status:   {account.Status}");
    Console.WriteLine($"Currency:         {account.Currency}");
    Console.WriteLine($"Cash:             {FormatMoney(account.Cash)}");
    Console.WriteLine($"Buying power:     {FormatMoney(account.BuyingPower)}");
    Console.WriteLine($"Portfolio value:  {FormatMoney(account.PortfolioValue)}");
    Console.WriteLine($"Trading blocked:  {account.TradingBlocked}");
    Console.WriteLine($"Account blocked:  {account.AccountBlocked}");
}
catch (Exception exception)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("The Alpaca request failed.");
    Console.ResetColor();

    Console.WriteLine(exception.Message);
}

static string FormatMoney(string? value)
{
    return decimal.TryParse(
        value,
        NumberStyles.Number,
        CultureInfo.InvariantCulture,
        out decimal amount)
        ? amount.ToString("C")
        : value ?? "Unavailable";
}