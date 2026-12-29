using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.Databento.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for Databento.
/// </summary>
public interface IDatabentoOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached Databento client.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}
