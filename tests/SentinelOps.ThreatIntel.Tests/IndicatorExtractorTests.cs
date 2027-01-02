using SentinelOps.ThreatIntel.Extractor;
using SentinelOps.Core.Entities;

namespace SentinelOps.ThreatIntel.Tests;

public class IndicatorExtractorTests
{
    #region Indicator Extraction Tests

    [Fact]
    public void ExtractIndicators_MultipleIndicatorTypes_ReturnsAllIndicators()
    {
        string json = """
        {
            "sourceIp": "192.168.1.10",
            "destinationUrl": "https://example.com/login",
            "fileHash": "d41d8cd98f00b204e9800998ecf8427e",
            "email": "analyst@example.com",
            "domain": "malicious.example"
        }
        """;

        IndicatorExtractor extractor = new();

        var results = extractor.ExtractIndicators(json);

        Assert.Equal(5, results.Count);

        Assert.Contains(results, x => x.Type == IndicatorType.IpAddress);
        Assert.Contains(results, x => x.Type == IndicatorType.Url);
        Assert.Contains(results, x => x.Type == IndicatorType.FileHash);
        Assert.Contains(results, x => x.Type == IndicatorType.EmailAddress);
        Assert.Contains(results, x => x.Type == IndicatorType.Domain);
    }

    [Fact]
    public void ExtractIndicators_DuplicateIndicators_PreservesAllOccurrences()
    {
        string json = """
        {
            "sourceIp": "192.168.1.10",
            "destinationIp": "192.168.1.10",
            "relatedIp": "192.168.1.10"
        }
        """;

        IndicatorExtractor extractor = new();

        var results = extractor.ExtractIndicators(json);

        Assert.Equal(3, results.Count);

        Assert.All(results, x =>
            Assert.Equal(IndicatorType.IpAddress, x.Type));

        Assert.Equal(
            3,
            results.Select(x => x.Value).Distinct().Count() == 1
                ? results.Count
                : 0);

        Assert.Contains(results, x => x.FieldName == "$.sourceIp");
        Assert.Contains(results, x => x.FieldName == "$.destinationIp");
        Assert.Contains(results, x => x.FieldName == "$.relatedIp");
    }

    [Fact]
    public void ExtractIndicators_NestedJson_ExtractsIndicatorsWithCorrectPaths()
    {
        string json = """
        {
            "event": {
                "network": {
                    "sourceIp": "192.168.1.10"
                }
            }
        }
        """;

        IndicatorExtractor extractor = new();

        var results = extractor.ExtractIndicators(json);

        Assert.Single(results);

        Assert.Equal(IndicatorType.IpAddress, results[0].Type);
        Assert.Equal("$.event.network.sourceIp", results[0].FieldName);
    }

    [Fact]
    public void ExtractIndicators_JsonArray_ExtractsAllIndicators()
    {
        string json = """
        {
            "relatedIps": [
                "192.168.1.10",
                "192.168.1.20"
            ]
        }
        """;

        IndicatorExtractor extractor = new();

        var results = extractor.ExtractIndicators(json);

        Assert.Equal(2, results.Count);

        Assert.Contains(results, x => x.Value == "192.168.1.10");
        Assert.Contains(results, x => x.Value == "192.168.1.20");
    }

    #endregion

    #region IP Testing
    [Fact]
    public void ExtractIndicators_ValidIpv4_ReturnsIpIndicator()
    {
        // Arrange
        var extractor = new IndicatorExtractor();

        string jsonPayload = """
        {
            "sourceIp": "192.168.1.10"
        }
        """;

        // Act
        var results = extractor.ExtractIndicators(jsonPayload);

        // Assert
        Assert.Single(results);
        Assert.Equal(IndicatorType.IpAddress, results[0].Type);
        Assert.Equal("192.168.1.10", results[0].Value);
        Assert.Equal("$.sourceIp", results[0].FieldName);
    }

    [Fact]
    public void ExtractIndicators_SameIpInMultipleFields_ReturnsAllOccurrences()
    {
        // Arrange
        var extractor = new IndicatorExtractor();

        string jsonPayload = """
        {
            "sourceIp": "192.168.1.10",
            "destinationIp": "192.168.1.10",
            "relatedIp": "192.168.1.10"
        }
        """;

        // Act
        var results = extractor.ExtractIndicators(jsonPayload);

        // Assert
        Assert.Equal(3, results.Count);

        Assert.All(results, indicator =>
            Assert.Equal("192.168.1.10", indicator.Value));

        Assert.Equal(
            new[] { "$.sourceIp", "$.destinationIp", "$.relatedIp" },
            results.Select(indicator => indicator.FieldName));
    }

    [Fact]
    public void ExtractIndicators_ValidIpv6_ReturnsIpIndicator()
    {
        // Arrange
        var extractor = new IndicatorExtractor();

        string jsonPayload = """
        {
            "sourceIp": "2001:db8::1"
        }
        """;

        // Act
        var results = extractor.ExtractIndicators(jsonPayload);

        // Assert
        Assert.Single(results);
        Assert.Equal(IndicatorType.IpAddress, results[0].Type);
        Assert.Equal("2001:db8::1", results[0].Value);
        Assert.Equal("$.sourceIp", results[0].FieldName);
    }

    [Fact]
    public void ExtractIndicators_InvalidIp_ReturnsEmptyList()
    {
        // Arrange
        var extractor = new IndicatorExtractor();

        string jsonPayload = """
        {
            "sourceIp": "not-an-ip"
        }
        """;

        // Act
        var results = extractor.ExtractIndicators(jsonPayload);

        // Assert
        Assert.Empty(results);
    }

    #endregion
    
    #region URL Testing

    [Fact]
    public void ExtractIndicators_ValidHttpUrl_ReturnsUrlIndicator()
    {
        // Arrange
        string json = """{"url":"http://example.com"}""";
        IndicatorExtractor extractor = new();

        // Act
        var results = extractor.ExtractIndicators(json);

        // Assert
        Assert.Single(results);
        Assert.Equal(IndicatorType.Url, results[0].Type);
        Assert.Equal("http://example.com/", results[0].Value);
        Assert.Equal("$.url", results[0].FieldName);
    }

    [Fact]
    public void ExtractIndicators_ValidHttpsUrl_ReturnsUrlIndicator()
    {
        // Arrange
        string json = """{"url":"https://example.com"}""";
        IndicatorExtractor extractor = new();

        // Act
        var results = extractor.ExtractIndicators(json);

        // Assert
        Assert.Single(results);
        Assert.Equal(IndicatorType.Url, results[0].Type);
    }

    [Fact]
    public void ExtractIndicators_UrlWithPathAndQuery_PreservesPathAndQuery()
    {
        // Arrange
        string json = """{"url":"https://example.com/Login?User=Admin"}""";
        IndicatorExtractor extractor = new();

        // Act
        var results = extractor.ExtractIndicators(json);

        // Assert
        Assert.Single(results);
        Assert.Equal(IndicatorType.Url, results[0].Type);
        Assert.Equal("https://example.com/Login?User=Admin", results[0].Value);
    }

    [Fact]
    public void ExtractIndicators_UppercaseUrlHost_NormalizesHostOnly()
    {
        // Arrange
        string json = """{"url":"HTTPS://EXAMPLE.COM/Login"}""";
        IndicatorExtractor extractor = new();

        // Act
        var results = extractor.ExtractIndicators(json);

        // Assert
        Assert.Single(results);
        Assert.Equal(IndicatorType.Url, results[0].Type);
        Assert.Equal("https://example.com/Login", results[0].Value);
    }

    [Fact]
    public void ExtractIndicators_RelativeUrl_ReturnsNoIndicators()
    {
        // Arrange
        string json = """{"url":"/login"}""";
        IndicatorExtractor extractor = new();

        // Act
        var results = extractor.ExtractIndicators(json);

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public void ExtractIndicators_FtpUrl_ReturnsNoIndicators()
    {
        // Arrange
        string json = """{"url":"ftp://example.com/file.txt"}""";
        IndicatorExtractor extractor = new();

        // Act
        var results = extractor.ExtractIndicators(json);

        // Assert
        Assert.Empty(results);
    }

    #endregion

    #region Domain Testing
    [Fact]
    public void ExtractIndicators_ValidDomain_ReturnsDomainIndicator()
    {
        var extractor = new IndicatorExtractor();

        string jsonPayload = """
        {
            "destinationDomain": "example.com"
        }
        """;

        var results = extractor.ExtractIndicators(jsonPayload);

        Assert.Single(results);
        Assert.Equal(IndicatorType.Domain, results[0].Type);
        Assert.Equal("example.com", results[0].Value);
        Assert.Equal("$.destinationDomain", results[0].FieldName);
    }

    [Fact]
    public void ExtractIndicators_ValidSubdomain_ReturnsDomainIndicator()
    {
        var extractor = new IndicatorExtractor();

        string jsonPayload = """
        {
            "domain": "mail.example.com"
        }
        """;

        var results = extractor.ExtractIndicators(jsonPayload);

        Assert.Single(results);
        Assert.Equal(IndicatorType.Domain, results[0].Type);
        Assert.Equal("mail.example.com", results[0].Value);
    }

    [Fact]
    public void ExtractIndicators_UppercaseDomain_NormalizesToLowercase()
    {
        var extractor = new IndicatorExtractor();

        string jsonPayload = """
        {
            "domain": "MAIL.EXAMPLE.COM"
        }
        """;

        var results = extractor.ExtractIndicators(jsonPayload);

        Assert.Single(results);
        Assert.Equal("mail.example.com", results[0].Value);
    }

    [Fact]
    public void ExtractIndicators_SingleLabelHostname_ReturnsEmptyList()
    {
        var extractor = new IndicatorExtractor();

        string jsonPayload = """
        {
            "hostname": "fileserver"
        }
        """;

        var results = extractor.ExtractIndicators(jsonPayload);

        Assert.Empty(results);
    }

    [Fact]
    public void ExtractIndicators_Url_DoesNotReturnDomainIndicator()
    {
        var extractor = new IndicatorExtractor();

        string jsonPayload = """
        {
            "url": "https://example.com/login"
        }
        """;

        var results = extractor.ExtractIndicators(jsonPayload);

        Assert.Single(results);
        Assert.Equal(IndicatorType.Url, results[0].Type);
        Assert.NotEqual(IndicatorType.Domain, results[0].Type);
    }

    [Fact]
    public void ExtractIndicators_DomainWithTrailingDot_RemovesTrailingDot()
    {
        var extractor = new IndicatorExtractor();

        string jsonPayload = """
        {
            "domain": "example.com."
        }
        """;

        var results = extractor.ExtractIndicators(jsonPayload);

        Assert.Single(results);
        Assert.Equal("example.com", results[0].Value);
        Assert.Equal(IndicatorType.Domain, results[0].Type);
    }

    [Fact]
    public void ExtractIndicators_DomainWithEmptyLabel_ReturnsEmptyList()
    {
        var extractor = new IndicatorExtractor();

        string jsonPayload = """
        {
            "domain": "example..com"
        }
        """;

        var results = extractor.ExtractIndicators(jsonPayload);

        Assert.Empty(results);
    }
    #endregion

    #region Hashing

    [Fact]
    public void ExtractIndicators_ValidMd5_ReturnsFileHash()
    {
        string json = """{"hash":"d41d8cd98f00b204e9800998ecf8427e"}""";
        IndicatorExtractor extractor = new();

        var results = extractor.ExtractIndicators(json);

        Assert.Single(results);
        Assert.Equal(IndicatorType.FileHash, results[0].Type);
        Assert.Equal("$.hash", results[0].FieldName);
    }

    [Fact]
    public void ExtractIndicators_ValidSha1_ReturnsFileHash()
    {
        string json = """{"hash":"da39a3ee5e6b4b0d3255bfef95601890afd80709"}""";
        IndicatorExtractor extractor = new();

        var results = extractor.ExtractIndicators(json);

        Assert.Single(results);
        Assert.Equal(IndicatorType.FileHash, results[0].Type);
    }

    [Fact]
    public void ExtractIndicators_ValidSha256_ReturnsFileHash()
    {
        string json = """{"hash":"e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855"}""";
        IndicatorExtractor extractor = new();

        var results = extractor.ExtractIndicators(json);

        Assert.Single(results);
        Assert.Equal(IndicatorType.FileHash, results[0].Type);
    }

    [Fact]
    public void ExtractIndicators_UppercaseHash_NormalizesToLowercase()
    {
        string json = """{"hash":"D41D8CD98F00B204E9800998ECF8427E"}""";
        IndicatorExtractor extractor = new();

        var results = extractor.ExtractIndicators(json);

        Assert.Single(results);
        Assert.Equal("d41d8cd98f00b204e9800998ecf8427e", results[0].Value);
    }

    [Fact]
    public void ExtractIndicators_HashWithInvalidCharacters_ReturnsNoIndicators()
    {
        string json = """{"hash":"d41d8cd98f00b204e9800998ecf8427g"}""";
        IndicatorExtractor extractor = new();

        var results = extractor.ExtractIndicators(json);

        Assert.Empty(results);
    }

    [Fact]
    public void ExtractIndicators_UnsupportedHashLength_ReturnsNoIndicators()
    {
        string json = """{"hash":"d41d8cd98f00b204"}""";
        IndicatorExtractor extractor = new();

        var results = extractor.ExtractIndicators(json);

        Assert.Empty(results);
    }

    #endregion

    #region Email 

    [Fact]
    public void ExtractIndicators_ValidEmail_ReturnsEmailIndicator()
    {
        string json = """
        {
            "email": "exampleemail@gmail.com"
        }
        """;

        IndicatorExtractor extractor = new();

        var results = extractor.ExtractIndicators(json);

        Assert.Single(results);
        Assert.Equal(IndicatorType.EmailAddress, results[0].Type);
        Assert.Equal("exampleemail@gmail.com", results[0].Value);
        Assert.Equal("$.email", results[0].FieldName);
    }

    [Fact]
    public void ExtractIndicators_EmailWithUppercaseDomain_NormalizesDomain()
    {
        string json = """
        {
            "email": "Security.Team@EXAMPLE.COM"
        }
        """;

        IndicatorExtractor extractor = new();

        var results = extractor.ExtractIndicators(json);

        Assert.Single(results);
        Assert.Equal("Security.Team@example.com", results[0].Value);
    }

    [Fact]
    public void ExtractIndicators_EmailPreservesLocalPartCasing()
    {
        string json = """
        {
            "email": "Security.Team@EXAMPLE.COM"
        }
        """;

        IndicatorExtractor extractor = new();

        var results = extractor.ExtractIndicators(json);

        Assert.Single(results);
        Assert.Equal(
            "Security.Team@example.com",
            results[0].Value);
    }

    [Fact]
    public void ExtractIndicators_InvalidEmail_ReturnsNoIndicators()
    {
        string json = """
        {
            "email": "not-an-email"
        }
        """;

        IndicatorExtractor extractor = new();

        var results = extractor.ExtractIndicators(json);

        Assert.Empty(results);
    }

    [Fact]
    public void ExtractIndicators_EmailWithMultipleAtSymbols_ReturnsNoIndicators()
    {
        string json = """
        {
            "email": "user@@example.com"
        }
        """;

        IndicatorExtractor extractor = new();

        var results = extractor.ExtractIndicators(json);

        Assert.Empty(results);
    }

    [Fact]
    public void ExtractIndicators_EmailWithoutLocalPart_ReturnsNoIndicators()
    {
        string json = """
        {
            "email": "@example.com"
        }
        """;

        IndicatorExtractor extractor = new();

        var results = extractor.ExtractIndicators(json);

        Assert.Empty(results);
    }

    [Fact]
    public void ExtractIndicators_EmailWithWhitespace_ReturnsNoIndicators()
    {
        string json = """
        {
            "email": "user name@example.com"
        }
        """;

        IndicatorExtractor extractor = new();

        var results = extractor.ExtractIndicators(json);

        Assert.Empty(results);
    }

    #endregion
}