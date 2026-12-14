using CompanyDirectory.Api.Services;

namespace CompanyDirectory.Api.Tests.Services;

public class DomainMatcherTests
{
    [Theory]
    [InlineData("Contoso", "https://www.contoso.com")]
    [InlineData("The Walt Disney Company", "https://disney.com")]
    [InlineData("Coca-Cola", "https://www.cocacola.com")]
    [InlineData("Coca-Cola", "https://coca-cola.com")]
    [InlineData("Disney", "https://careers.disney.com")]
    [InlineData("BBC", "https://www.bbc.co.uk")]
    [InlineData("IBM", "https://www.ibm.com")]
    public void IsRelevant_NameMatchesDomain_ReturnsTrue(string name, string websiteUrl)
    {
        Assert.True(DomainMatcher.IsRelevant(name, websiteUrl));
    }

    [Theory]
    [InlineData("Acme", "https://example.com")]
    [InlineData("Banana Republic", "https://ban.com")]
    [InlineData("Acme", "not a url")]
    public void IsRelevant_NameDoesNotMatchDomain_ReturnsFalse(string name, string websiteUrl)
    {
        Assert.False(DomainMatcher.IsRelevant(name, websiteUrl));
    }

    [Theory]
    [InlineData("https://www.contoso.com/careers", "contoso.com")]
    [InlineData("https://careers.disney.com", "careers.disney.com")]
    [InlineData("https://WWW.IBM.com", "ibm.com")]
    public void GetHost_AbsoluteUrl_ReturnsLowercaseHostWithoutWww(string url, string expected)
    {
        Assert.Equal(expected, DomainMatcher.GetHost(url));
    }

    [Fact]
    public void GetHost_RelativeUrl_ReturnsNull()
    {
        Assert.Null(DomainMatcher.GetHost("contoso.com"));
    }

    [Theory]
    [InlineData("contoso.com", "contoso")]
    [InlineData("careers.disney.com", "disney")]
    [InlineData("bbc.co.uk", "bbc")]
    [InlineData("coca-cola.com", "cocacola")]
    public void GetMainLabel_Host_ReturnsOrganizationLabel(string host, string expected)
    {
        Assert.Equal(expected, DomainMatcher.GetMainLabel(host));
    }

    [Theory]
    [InlineData("contoso.com")]
    [InlineData("www.contoso.com")]
    [InlineData("https://www.contoso.com/")]
    [InlineData("  HTTP://Contoso.com/careers  ")]
    public void NormalizeSearchTerm_DomainOrUrl_ReturnsBareDomain(string term)
    {
        Assert.Equal("contoso.com", DomainMatcher.NormalizeSearchTerm(term));
    }
}
