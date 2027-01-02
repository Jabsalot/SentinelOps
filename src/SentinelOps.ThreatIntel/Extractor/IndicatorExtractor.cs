using SentinelOps.Application.Interfaces;
using SentinelOps.Application.Models;
using SentinelOps.Core.Entities;
using System.Text.Json;
using System.Buffers;
using System.Net;
using System.Net.Mail;

namespace SentinelOps.ThreatIntel.Extractor;

public class IndicatorExtractor : IIndicatorExtractor
{
    /// <summary>
    /// Entry point; parses JSON and corrdinates extraction of indicators from the security event payload.
    /// </summary>
    /// <param name="jsonPayload"></param>
    /// <returns></returns>
    public IReadOnlyList<ExtractedIndicator> ExtractIndicators(
        string jsonPayload)
    {
        // Parse the JSON payload and traverse it to extract indicators
        List<(string value, string FieldName)> extractedIndicators = new();
        using (JsonDocument document = JsonDocument.Parse(jsonPayload))
        {
            TraverseJson(document.RootElement, "$", extractedIndicators);
        }

        // Perform IOC extraction on the collected string values
        List<ExtractedIndicator> results = new();
        foreach (var (value, fieldName) in extractedIndicators)
        {
            ExtractedIndicator? indicator;

            if (TryExtractURL(value, fieldName, out indicator))
            {
                results.Add(indicator!);
            }
            else if (TryExtractIpAddress(value, fieldName, out indicator))
            {
                results.Add(indicator!);
            }
            else if (TryExtractHash(value, fieldName, out indicator))
            {
                results.Add(indicator!);
            }
            else if (TryExtractEmail(value, fieldName, out indicator))
            {
                results.Add(indicator!);
            }
            else if (TryExtractDomain(value, fieldName, out indicator))
            {
                results.Add(indicator!);
            }
        }
        
        return results;
    }

    /// <summary>
    /// Recursively traverses a JSON element and collects string values
    /// along with their corresponding field paths.
    /// 
    /// Possible improvements:
    /// - Limit the depth of recursion to avoid stack overflow on deeply nested JSON and malicious payloads.
    /// - Limit the number of extracted values to avoid memory exhaustion on large payloads and malicious
    /// - Modify how we represent JSON paths to make them more human-readable and easier to understand.
    /// </summary>
    /// <param name="element"></param>
    /// <param name="currentPath"></param>
    /// <param name="results"></param>
    private void TraverseJson(
        JsonElement element,
        string currentPath,
        List<(string value, string FieldName)> results)
    {
        switch (element.ValueKind)
        {
            // The recursive case: if the element is an object, we need to traverse its properties.
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    TraverseJson(property.Value, $"{currentPath}.{property.Name}", results);
                }
                break;

            // The recursive case: if the element is an array, we need to traverse its items.
            case JsonValueKind.Array:
                int index = 0;
                foreach (var item in element.EnumerateArray())
                {
                    TraverseJson(item, $"{currentPath}[{index}]", results);
                    index++;
                }
                break;

            // The base case: if the element is a scalar value, we add it to the results.
            case JsonValueKind.String:
                results.Add((element.GetString()!, currentPath));
                break;

            default:
                break;
        }
    }

    private bool TryExtractIpAddress(
        string value,
        string fieldName,
        out ExtractedIndicator? indicator)
    {
        indicator = null;

        // Attempt to parse the string as an IP address
        if (!IPAddress.TryParse(value, out IPAddress? address))
        {
            return false;
        }

        // If successful, create an ExtractedIndicator for the IP address
        indicator = new ExtractedIndicator
        {
            Type = IndicatorType.IpAddress,
            Value = address.ToString(),
            FieldName = fieldName
        };

        return true;
    }

    private bool TryExtractURL(
        string value,
        string fieldName,
        out ExtractedIndicator? indicator)
    {
        indicator = null;

        // Ensure no null or white spaces
        if (string.IsNullOrWhiteSpace(value) ||
            value.Any(char.IsWhiteSpace))
        {
            return false;
        }

        // Require an absolute URL
        if (!Uri.TryCreate(value, UriKind.Absolute, out Uri? uri))
        {
            return false;
        }

        // Only allow http and https schema
        if (!uri.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) && 
            !uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        // Ensure a valid host
        if (string.IsNullOrWhiteSpace(uri.Host) || uri.HostNameType == UriHostNameType.Unknown)
        {
            return false;
        }

        var builder = new UriBuilder(uri)
        {
            Scheme = uri.Scheme.ToLowerInvariant(),
            Host = uri.Host.ToLowerInvariant()
        };

        string resultURI = builder.Uri.AbsoluteUri;

        indicator = new ExtractedIndicator
        {
            Type = IndicatorType.Url,
            Value = resultURI,
            FieldName = fieldName
        };

        return true;
    }

    private bool TryExtractDomain(
        string value, 
        string fieldName, 
        out ExtractedIndicator? indicator)
    {
        indicator = null;

        // Reject anything that is empty or 
        // contains a white space character
        if (string.IsNullOrWhiteSpace(value) ||
            value.Any(char.IsWhiteSpace))
        {
            return false;
        }

        // Reject anything that IPAddress.TryParse() recognizes
        if (IPAddress.TryParse(value, out _))
        {
            return false;
        }

        // Reject URL-like values
        if (Uri.TryCreate(value, UriKind.Absolute, out Uri? uri) &&
            !string.IsNullOrEmpty(uri.Scheme))
        {
            return false;
        }

        // Ensure the value is in lowercase
        value = value.ToLowerInvariant();

        // We allow for trailing '.' so we remove only one to allow
        // for valid DNS notation
        if (value.EndsWith('.'))
        {
            value = value[..^1];
        }

        // Require at least two DNS labels and
        // ensure no empty or null labels
        string[] labels = value.Split('.');
        if (labels.Length < 2 || labels.Any(string.IsNullOrEmpty))
        {
            return false;
        }

        // Ensures no IPv4 or IPv6 or Unknown doest not get through
        if (Uri.CheckHostName(value) != UriHostNameType.Dns)
        {
            return false;
        }

        // Create the extracted indicator
        indicator = new ExtractedIndicator
        {
            Type = IndicatorType.Domain,
            Value = value,
            FieldName = fieldName
        };

        return true;
    }

    private bool TryExtractHash(
        string value,
        string fieldName,
        out ExtractedIndicator? indicator)
    {
        indicator = null;

        if (string.IsNullOrWhiteSpace(value) || 
            value.Any(char.IsWhiteSpace))
        {
            return false;
        }

        // All characters must be Hexadecimal based
        if (!value.All(char.IsAsciiHexDigit))
        {
            return false;
        }

        // A hash size must correspond to MD5, SHA-1, or SHA-256
        if (value.Length != 32 &&
            value.Length != 40 &&
            value.Length != 64)
        {
            return false;
        }

        // A hash must be normalized to lowercase
        value = value.ToLowerInvariant();

        indicator = new ExtractedIndicator
        {
            Type = IndicatorType.FileHash,
            Value = value,
            FieldName = fieldName
        };

        return true;
    }

    private bool TryExtractEmail(
        string value,
        string fieldName,
        out ExtractedIndicator? indicator)
    {
        indicator = null;

        if (string.IsNullOrWhiteSpace(value) ||
            value.Any(char.IsWhiteSpace))
        {
            return false;
        }

        // Try to create mail address from the value
        if (!MailAddress.TryCreate(value, out MailAddress? mailAddress))
        {
            return false;
        }

        // Ensure the normalized address matches the original value
        if (!mailAddress.Address.Equals(value, StringComparison.Ordinal))
        {
            return false;
        }

        // split address into local and domain parts and ensure both are non-empty
        string[] parts = mailAddress.Address.Split('@');
        if (parts.Length != 2 ||
            string.IsNullOrWhiteSpace(parts[0]) ||
            string.IsNullOrWhiteSpace(parts[1]))
        {
            return false;
        }

        // Normalize the email address to lowercase for the domain portion
        string normalizedEmail = 
            $"{parts[0]}@{parts[1].ToLowerInvariant()}";

        indicator = new ExtractedIndicator
        {
            Type = IndicatorType.EmailAddress,
            Value = normalizedEmail,
            FieldName = fieldName
        };

        return true;
    }
}