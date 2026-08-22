using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace Minisource.Common.Extensions;

/// <summary>
/// Extension methods for Persian/Arabic string handling, validation, and conversion.
/// </summary>
public static class StringExtensions
{
    // ──────────────────────────────────────────────
    //  Persian Digit Conversion
    // ──────────────────────────────────────────────

    /// <summary>
    /// Converts English digits (0-9) to Persian digits (۰-۹).
    /// </summary>
    public static string ToPersianDigits(this string str)
    {
        if (string.IsNullOrWhiteSpace(str)) return str;

        var sb = new StringBuilder(str.Length);
        foreach (var c in str)
        {
            sb.Append(c switch
            {
                '0' => '۰', '1' => '۱', '2' => '۲', '3' => '۳', '4' => '۴',
                '5' => '۵', '6' => '۶', '7' => '۷', '8' => '۸', '9' => '۹',
                _ => c
            });
        }
        return sb.ToString();
    }

    /// <summary>
    /// Converts Persian/Arabic digits to English digits (0-9).
    /// Handles both standard Persian (۰-۹) and Arabic (٠-٩) digit ranges.
    /// </summary>
    public static string ToEnglishDigits(this string str)
    {
        if (string.IsNullOrWhiteSpace(str)) return str;

        var sb = new StringBuilder(str.Length);
        foreach (var c in str)
        {
            sb.Append(c switch
            {
                '۰' or '٠' => '0', '۱' or '١' => '1', '۲' or '٢' => '2',
                '۳' or '٣' => '3', '۴' or '٤' => '4', '۵' or '٥' => '5',
                '۶' or '٦' => '6', '۷' or '٧' => '7', '۸' or '٨' => '8',
                '۹' or '٩' => '9',
                _ => c
            });
        }
        return sb.ToString();
    }

    // ──────────────────────────────────────────────
    //  Persian Character Normalization
    // ──────────────────────────────────────────────

    /// <summary>
    /// Normalizes Persian/Arabic characters — unifies variant forms of ی, ک, ه, and non-breaking spaces.
    /// </summary>
    public static string NormalizePersian(this string str)
    {
        if (string.IsNullOrWhiteSpace(str)) return str;

        return str
            .Replace("ﮎ", "ک").Replace("ﮏ", "ک").Replace("ﮐ", "ک").Replace("ﮑ", "ک")
            .Replace("ك", "ک")
            .Replace("ي", "ی")
            .Replace("ھ", "ه")
            .Replace(" ", " ")   // non-breaking space
            .Replace("‌", " ");   // zero-width non-joiner
    }

    // ──────────────────────────────────────────────
    //  Composite Cleaning
    // ──────────────────────────────────────────────

    /// <summary>
    /// Cleans a string by trimming, normalizing Persian characters, converting digits
    /// to English, and returning null for empty results.
    /// </summary>
    public static string? CleanString(this string? str)
    {
        if (string.IsNullOrWhiteSpace(str)) return str;

        return str
            .Trim()
            .NormalizePersian()
            .ToEnglishDigits()
            .NullIfEmpty();
    }

    /// <summary>
    /// Returns null if the string is empty, otherwise the string itself.
    /// </summary>
    public static string? NullIfEmpty(this string str)
    {
        return str.Length == 0 ? null : str;
    }

    // ──────────────────────────────────────────────
    //  Mobile Number Formatting
    // ──────────────────────────────────────────────

    /// <summary>
    /// Formats an Iranian mobile number to standard +98 format.
    /// Accepts inputs with or without leading 0, +98, or 0098 prefixes.
    /// </summary>
    public static string FormatMobileNumber(string inputNumber)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(inputNumber, nameof(inputNumber));

        var cleaned = Regex.Replace(inputNumber, @"[^\d]", "");
        cleaned = cleaned.TrimStart('0');

        if (string.IsNullOrEmpty(cleaned))
            throw new ArgumentException("شماره موبایل خود را در سامانه تکمیل کنید");

        if (cleaned.StartsWith("98") && cleaned.Length > 10)
            return "+" + cleaned;

        if (cleaned.StartsWith("0098"))
            return "+" + cleaned[2..];

        return "+98" + cleaned;
    }

    // ──────────────────────────────────────────────
    //  Validation
    // ──────────────────────────────────────────────

    /// <summary>
    /// Returns true if the string is a valid email address.
    /// </summary>
    public static bool IsEmail(this string inputText)
    {
        return !string.IsNullOrWhiteSpace(inputText) && new EmailAddressAttribute().IsValid(inputText);
    }

    /// <summary>
    /// Returns true if the string represents a numeric value (after converting Persian digits).
    /// </summary>
    public static bool IsNumeric(this string inputText)
    {
        if (string.IsNullOrWhiteSpace(inputText)) return false;
        return long.TryParse(inputText.ToEnglishDigits(), NumberStyles.Number, CultureInfo.InvariantCulture, out _);
    }

    // ──────────────────────────────────────────────
    //  Type Conversion
    // ──────────────────────────────────────────────

    /// <summary>
    /// Converts a string to the specified type using TypeDescriptor.
    /// Handles bool "0"/"1" as a special case.
    /// </summary>
    public static T? ConvertTo<T>(this string input, T? defaultValue = default)
    {
        if (string.IsNullOrEmpty(input)) return defaultValue;

        var converter = TypeDescriptor.GetConverter(typeof(T));
        if (converter is null) return defaultValue;

        try
        {
            return (T)converter.ConvertFromString(input)!;
        }
        catch
        {
            if (typeof(T) == typeof(bool))
            {
                if (input == "0") return (T)(object)false;
                if (input == "1") return (T)(object)true;
            }
            return defaultValue;
        }
    }

    /// <summary>
    /// Converts a string to its integer representation.
    /// </summary>
    public static int ToInt(this string value) => Convert.ToInt32(value);

    /// <summary>
    /// Converts a string to its decimal representation.
    /// </summary>
    public static decimal ToDecimal(this string value) => Convert.ToDecimal(value);

    // ──────────────────────────────────────────────
    //  Hashing & Slug
    // ──────────────────────────────────────────────

    /// <summary>
    /// Computes the MD5 hash of the string as a lowercase hex string.
    /// </summary>
    public static string ToMd5(this string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;

        var inputBytes = Encoding.ASCII.GetBytes(input);
        var hash = MD5.HashData(inputBytes);

        var sb = new StringBuilder(hash.Length * 2);
        foreach (var b in hash) sb.Append(b.ToString("x2"));
        return sb.ToString();
    }

    /// <summary>
    /// Converts a string to a URL-friendly slug.
    /// Replaces invalid characters with hyphens and normalizes whitespace.
    /// </summary>
    public static string ToSlug(this string slug)
    {
        if (string.IsNullOrWhiteSpace(slug)) return string.Empty;

        slug = slug.Trim();
        slug = Regex.Replace(slug, @"[^a-zA-Z0-9\-آ-ی_]", "-");
        slug = Regex.Replace(slug, @"\s+", "-");
        slug = Regex.Replace(slug, @"[-]{2,}", "-");
        slug = slug.Trim('-');
        return slug;
    }

    // ──────────────────────────────────────────────
    //  Query String Utility
    // ──────────────────────────────────────────────

    /// <summary>
    /// Converts an object's public properties to a URL query string.
    /// </summary>
    public static string ToQueryString(object viewModel) =>
        string.Join("&", viewModel.GetType().GetProperties()
            .Where(p => p.GetValue(viewModel) != null)
            .Select(p => $"{p.Name}={HttpUtility.UrlEncode(p.GetValue(viewModel)?.ToString())}"));
}
