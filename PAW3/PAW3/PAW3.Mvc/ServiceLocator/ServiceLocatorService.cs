using Microsoft.Extensions.Configuration;
using PAW3.Architecture;
using PAW3.Architecture.Providers;

namespace PAW3.Mvc.ServiceLocator;

public interface IServiceLocatorService
{
    Task<IEnumerable<string>> GetDataAsync(string id);
}

public class ServiceLocatorService(IRestProvider restProvider) : IServiceLocatorService
{
    private readonly IRestProvider _restProvider = restProvider;

    public async Task<IEnumerable<string>> GetDataAsync(string id)
    {
        var response = await _restProvider.GetAsync("https://localhost:7130/api/ServiceLocator/", id);
        return await JsonProvider.DeserializeAsync<IEnumerable<string>>(response);
    }
}
