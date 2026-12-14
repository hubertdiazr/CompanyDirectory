using CompanyDirectory.Api.Validation;

namespace CompanyDirectory.Api.Tests.Validation;

public class HttpUrlAttributeTests
{
    private readonly HttpUrlAttribute _attribute = new();

    [Theory]
    [InlineData("https://www.example.com")]
    [InlineData("http://acme.com")]
    [InlineData("https://careers.example.com/jobs?page=1")]
    public void IsValid_AbsoluteHttpOrHttpsUrl_ReturnsTrue(string url)
    {
        Assert.True(_attribute.IsValid(url));
    }

    [Theory]
    [InlineData("ftp://acme.com")]
    [InlineData("acme.com")]
    [InlineData("not a url")]
    public void IsValid_InvalidOrNonHttpUrl_ReturnsFalse(string url)
    {
        Assert.False(_attribute.IsValid(url));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void IsValid_NullOrEmpty_ReturnsTrueBecauseRequiredReportsIt(string? url)
    {
        Assert.True(_attribute.IsValid(url));
    }
}
