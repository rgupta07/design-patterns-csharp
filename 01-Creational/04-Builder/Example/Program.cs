// Builder Pattern — demo (fluent flavor)
//
// Scenario: building an HTTP request. It has one required piece (the URL)
// and many optional knobs (method, headers, query params, body, timeout).
// A telescoping constructor would be a nightmare; a fluent builder reads
// like a description of the request.

var request = new HttpRequestBuilder("https://api.example.com/orders")
    .Method("POST")
    .AddHeader("Authorization", "Bearer abc123")
    .AddHeader("Content-Type", "application/json")
    .AddQueryParam("dryRun", "true")
    .Body("{ \"item\": \"widget\", \"qty\": 3 }")
    .Timeout(30)
    .Build();

Console.WriteLine(request);

Console.WriteLine();

// A minimal request: only the required URL, everything else defaults.
var ping = new HttpRequestBuilder("https://api.example.com/health").Build();
Console.WriteLine(ping);


// --- Product: immutable once built ---
public class HttpRequest
{
    public string Url { get; }
    public string Method { get; }
    public IReadOnlyDictionary<string, string> Headers { get; }
    public IReadOnlyDictionary<string, string> QueryParams { get; }
    public string? Body { get; }
    public int TimeoutSeconds { get; }

    internal HttpRequest(
        string url,
        string method,
        IReadOnlyDictionary<string, string> headers,
        IReadOnlyDictionary<string, string> queryParams,
        string? body,
        int timeoutSeconds)
    {
        Url = url;
        Method = method;
        Headers = headers;
        QueryParams = queryParams;
        Body = body;
        TimeoutSeconds = timeoutSeconds;
    }

    public override string ToString()
    {
        var query = QueryParams.Count == 0
            ? ""
            : "?" + string.Join("&", QueryParams.Select(kv => $"{kv.Key}={kv.Value}"));
        var headers = Headers.Count == 0
            ? "    (none)"
            : string.Join("\n", Headers.Select(kv => $"    {kv.Key}: {kv.Value}"));

        return $"{Method} {Url}{query}  (timeout {TimeoutSeconds}s)\n" +
               $"  Headers:\n{headers}\n" +
               $"  Body: {Body ?? "(none)"}";
    }
}

// --- Builder ---
public class HttpRequestBuilder
{
    private readonly string _url;                                   // required
    private string _method = "GET";                                 // optional w/ default
    private readonly Dictionary<string, string> _headers = new();
    private readonly Dictionary<string, string> _queryParams = new();
    private string? _body;
    private int _timeoutSeconds = 100;

    // The one required input is a constructor parameter — you can't build
    // a request without a URL.
    public HttpRequestBuilder(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("URL is required.", nameof(url));
        _url = url;
    }

    public HttpRequestBuilder Method(string method)
    {
        _method = method.ToUpperInvariant();
        return this;
    }

    public HttpRequestBuilder AddHeader(string key, string value)
    {
        _headers[key] = value;
        return this;
    }

    public HttpRequestBuilder AddQueryParam(string key, string value)
    {
        _queryParams[key] = value;
        return this;
    }

    public HttpRequestBuilder Body(string body)
    {
        _body = body;
        return this;
    }

    public HttpRequestBuilder Timeout(int seconds)
    {
        _timeoutSeconds = seconds;
        return this;
    }

    public HttpRequest Build()
    {
        // Validation gate: catch invalid combinations before an object exists.
        if (_timeoutSeconds <= 0)
            throw new InvalidOperationException("Timeout must be positive.");
        if ((_method == "GET" || _method == "DELETE") && _body is not null)
            throw new InvalidOperationException($"{_method} requests should not carry a body.");

        return new HttpRequest(_url, _method, _headers, _queryParams, _body, _timeoutSeconds);
    }
}
