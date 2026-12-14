using System.ComponentModel.DataAnnotations;

namespace CompanyDirectory.Api.Validation;

/// <summary>
/// Requires an absolute URL with the http or https scheme.
/// Null or empty values are considered valid: [Required] reports those.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public class HttpUrlAttribute : ValidationAttribute
{
    public HttpUrlAttribute()
        : base("Website URL must be a valid absolute URL starting with http:// or https:// (e.g., https://www.example.com).")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is not string url || url.Length == 0)
        {
            return true;
        }

        return Uri.TryCreate(url, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
