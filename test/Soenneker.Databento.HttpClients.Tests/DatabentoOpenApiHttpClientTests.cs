using System.Linq;
using System.Threading.Tasks;
using Soenneker.Databento.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Databento.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class DatabentoOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IDatabentoOpenApiHttpClient _httpclient;

    public DatabentoOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IDatabentoOpenApiHttpClient>(true);
    }

    [Test]
    public async Task ConfiguresAndCachesClient()
    {
        var client = await _httpclient.Get();
        await Assert.That(client.BaseAddress?.AbsoluteUri).IsEqualTo("https://hist.databento.com/v0");
        await Assert.That(client.DefaultRequestHeaders.GetValues("Authorization").Single()).IsEqualTo("Basic dW5pdC10ZXN0LWtleTo=");
        await Assert.That(ReferenceEquals(client, await _httpclient.Get())).IsTrue();
    }
}
