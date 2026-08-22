using System.Text.Json;
using System.Text.Json.Serialization;

namespace Minisource.Common.Money;

/// <summary>
/// Money amount value object. Uses decimal internally, never double/float.
/// Supports JSON serialization as string to preserve precision.
/// </summary>
public sealed record MoneyAmount : IComparable<MoneyAmount>
{
    public decimal Value { get; }
    public string Currency { get; }

    public MoneyAmount(decimal value, string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency is required", nameof(currency));
        Value = value;
        Currency = currency.ToUpperInvariant();
    }

    public static MoneyAmount Zero(string currency) => new(0m, currency);

    public static MoneyAmount FromString(string amount, string currency)
    {
        if (!decimal.TryParse(amount, System.Globalization.NumberStyles.Number,
            System.Globalization.CultureInfo.InvariantCulture, out var value))
            throw new ArgumentException($"Invalid money amount: {amount}", nameof(amount));
        return new MoneyAmount(value, currency);
    }

    public static MoneyAmount Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Input is empty", nameof(input));

        var parts = input.Split(' ', 2, StringSplitOptions.TrimEntries);
        if (parts.Length < 2)
            throw new ArgumentException($"Invalid money format: {input}. Expected '<amount> <currency>'", nameof(input));

        return FromString(parts[0], parts[1]);
    }

    public override string ToString() => $"{Value} {Currency}";
    public string ToString(string format) => Value.ToString(format) + " " + Currency;

    public bool IsPositive => Value > 0;
    public bool IsNegative => Value < 0;
    public bool IsZero => Value == 0;
    public bool IsSameCurrency(MoneyAmount other) => Currency == other.Currency;

    public MoneyAmount Add(MoneyAmount other)
    {
        EnsureSameCurrency(other);
        return new MoneyAmount(Value + other.Value, Currency);
    }

    public MoneyAmount Subtract(MoneyAmount other)
    {
        EnsureSameCurrency(other);
        return new MoneyAmount(Value - other.Value, Currency);
    }

    public MoneyAmount Multiply(decimal factor)
        => new(Value * factor, Currency);

    public MoneyAmount Negate() => new(-Value, Currency);

    private void EnsureSameCurrency(MoneyAmount other)
    {
        if (!IsSameCurrency(other))
            throw new InvalidOperationException($"Currency mismatch: {Currency} vs {other.Currency}");
    }

    public int CompareTo(MoneyAmount? other)
    {
        if (other is null) return 1;
        EnsureSameCurrency(other);
        return Value.CompareTo(other.Value);
    }

    public static MoneyAmount operator +(MoneyAmount a, MoneyAmount b) => a.Add(b);
    public static MoneyAmount operator -(MoneyAmount a, MoneyAmount b) => a.Subtract(b);
    public static MoneyAmount operator -(MoneyAmount a) => a.Negate();
    public static bool operator <(MoneyAmount a, MoneyAmount b) => a.CompareTo(b) < 0;
    public static bool operator >(MoneyAmount a, MoneyAmount b) => a.CompareTo(b) > 0;
    public static bool operator <=(MoneyAmount a, MoneyAmount b) => a.CompareTo(b) <= 0;
    public static bool operator >=(MoneyAmount a, MoneyAmount b) => a.CompareTo(b) >= 0;
}

/// <summary>
/// JSON converter for MoneyAmount that serializes as a string "<value> <currency>"
/// for precision-safe API contracts.
/// </summary>
public sealed class MoneyAmountJsonConverter : JsonConverter<MoneyAmount>
{
    public override MoneyAmount Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var str = reader.GetString();
        if (str is null) throw new JsonException("Money amount cannot be null");
        return MoneyAmount.Parse(str);
    }

    public override void Write(Utf8JsonWriter writer, MoneyAmount value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}

/// <summary>
/// Decimal-to-string JSON converter for precision-safe money values.
/// Use when you want a plain decimal field to serialize as string in JSON.
/// </summary>
public sealed class DecimalStringJsonConverter : JsonConverter<decimal>
{
    public override decimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            var str = reader.GetString();
            if (decimal.TryParse(str, System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture, out var value))
                return value;
        }
        return reader.GetDecimal();
    }

    public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }
}
