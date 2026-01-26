using HyperV.SelfService.Shared.Models;
using System.Net.Http.Json;

namespace HyperV.SelfService.Web.Services;

public class VmService
{
    private readonly IHttpClientFactory _clientFactory;

    public VmService(IHttpClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    private HttpClient Api => _clientFactory.CreateClient("Api");

    public async Task<List<CatalogItem>> GetCatalogAsync()
    {
        return await Api.GetFromJsonAsync<List<CatalogItem>>("/api/catalog") ?? new();
    }

    public async Task<List<LabVm>> GetVmsAsync()
    {
        return await Api.GetFromJsonAsync<List<LabVm>>("/api/vms") ?? new();
    }

    public async Task DeployVmAsync(string catalogId, string vmName, int? hostId = null)
    {
        var url = $"/api/deploy?catalogId={catalogId}&vmName={vmName}";
        if (hostId.HasValue)
            url += $"&hostId={hostId}";
        
        var response = await Api.PostAsync(url, null);
        response.EnsureSuccessStatusCode();
    }

    // --- Host Management ---
    
    public async Task<List<HyperVHost>> GetHostsAsync()
    {
        return await Api.GetFromJsonAsync<List<HyperVHost>>("/api/hosts") ?? new();
    }

    public async Task<HyperVHost?> GetHostAsync(int id)
    {
        return await Api.GetFromJsonAsync<HyperVHost>($"/api/hosts/{id}");
    }

    public async Task AddHostAsync(HyperVHost host)
    {
        var response = await Api.PostAsJsonAsync("/api/hosts", host);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateHostAsync(int id, HyperVHost host)
    {
        var response = await Api.PutAsJsonAsync($"/api/hosts/{id}", host);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteHostAsync(int id)
    {
        var response = await Api.DeleteAsync($"/api/hosts/{id}");
        response.EnsureSuccessStatusCode();
    }

    public async Task TestHostAsync(int id)
    {
        var response = await Api.PostAsync($"/api/hosts/{id}/test", null);
        response.EnsureSuccessStatusCode();
    }

    // --- Discovery ---
    
    public async Task DiscoverHostAsync(int id)
    {
        var response = await Api.PostAsync($"/api/hosts/{id}/discover", null);
        response.EnsureSuccessStatusCode();
    }

    public async Task<HostResourcesDto?> GetHostResourcesAsync(int id)
    {
        return await Api.GetFromJsonAsync<HostResourcesDto>($"/api/hosts/{id}/resources");
    }

    public async Task<List<VirtualSwitch>> GetHostSwitchesAsync(int id)
    {
        return await Api.GetFromJsonAsync<List<VirtualSwitch>>($"/api/hosts/{id}/switches") ?? new();
    }

    public async Task<List<StorageVolume>> GetHostVolumesAsync(int id)
    {
        return await Api.GetFromJsonAsync<List<StorageVolume>>($"/api/hosts/{id}/volumes") ?? new();
    }

    public async Task<List<DiscoveredVM>> GetHostDiscoveredVmsAsync(int id)
    {
        return await Api.GetFromJsonAsync<List<DiscoveredVM>>($"/api/hosts/{id}/vms") ?? new();
    }
}

// DTO for resources endpoint
public class HostResourcesDto
{
    public HostResources? Resources { get; set; }
    public DateTime? LastDiscoveryAt { get; set; }
}
