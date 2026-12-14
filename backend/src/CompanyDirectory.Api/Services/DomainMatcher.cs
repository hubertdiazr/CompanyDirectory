using System.Text;

namespace CompanyDirectory.Api.Services;

/// <summary>
/// Domain rules shared by relevance validation and search: host extraction, main label and name matching.
/// </summary>
public static class DomainMatcher
{
    // Second-level labels used under a country code, e.g. bbc.co.uk or example.com.ar.
    private static readonly HashSet<string> SecondLevelLabels = ["co", "com", "org", "net", "gov", "ac", "edu"];

    /// <summary>
    /// Returns the lowercase host without a leading "www.", or <c>null</c> if the URL is not absolute.
    /// Example: https://www.contoso.com/careers → contoso.com
    /// </summary>
    public static string? GetHost(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return null;
        }

        return RemoveWwwPrefix(uri.Host.ToLowerInvariant());
    }

    /// <summary>
    /// Returns the label that identifies the organization, letters and digits only.
    /// Examples: careers.disney.com → disney, bbc.co.uk → bbc, coca-cola.com → cocacola
    /// </summary>
    public static string GetMainLabel(string host)
    {
        var labels = host.Split('.');

        string mainLabel;
        if (labels.Length >= 3 && SecondLevelLabels.Contains(labels[^2]) && labels[^1].Length == 2)
        {
            mainLabel = labels[^3];
        }
        else if (labels.Length >= 2)
        {
            mainLabel = labels[^2];
        }
        else
        {
            mainLabel = labels[0];
        }

        return new string(mainLabel.Where(char.IsLetterOrDigit).ToArray());
    }

    /// <summary>
    /// True if the domain's main label equals one word of the name, or several consecutive words joined.
    /// Examples: "The Walt Disney Company" + disney.com, "Coca-Cola" + cocacola.com
    /// </summary>
    public static bool IsRelevant(string name, string websiteUrl)
    {
        var host = GetHost(websiteUrl);
        if (host is null)
        {
            return false;
        }

        var mainLabel = GetMainLabel(host);
        if (mainLabel.Length == 0)
        {
            return false;
        }

        var words = SplitIntoWords(name);
        for (var start = 0; start < words.Count; start++)
        {
            var joined = "";
            for (var end = start; end < words.Count; end++)
            {
                joined += words[end];
                if (joined == mainLabel)
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Normalizes a search term so it can be compared with a host.
    /// Example: "  https://www.Contoso.com/careers " → contoso.com
    /// </summary>
    public static string NormalizeSearchTerm(string term)
    {
        var normalized = term.Trim().ToLowerInvariant();

        if (normalized.StartsWith("https://", StringComparison.Ordinal))
        {
            normalized = normalized["https://".Length..];
        }
        else if (normalized.StartsWith("http://", StringComparison.Ordinal))
        {
            normalized = normalized["http://".Length..];
        }

        normalized = RemoveWwwPrefix(normalized);

        var slashIndex = normalized.IndexOf('/');
        return slashIndex >= 0 ? normalized[..slashIndex] : normalized;
    }

    private static string RemoveWwwPrefix(string host) =>
        host.StartsWith("www.", StringComparison.Ordinal) ? host["www.".Length..] : host;

    // Lowercase words, split on any character that is not a letter or digit: "Coca-Cola" → [coca, cola].
    private static List<string> SplitIntoWords(string text)
    {
        var words = new List<string>();
        var current = new StringBuilder();

        foreach (var c in text.ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(c))
            {
                current.Append(c);
            }
            else if (current.Length > 0)
            {
                words.Add(current.ToString());
                current.Clear();
            }
        }

        if (current.Length > 0)
        {
            words.Add(current.ToString());
        }

        return words;
    }
}
