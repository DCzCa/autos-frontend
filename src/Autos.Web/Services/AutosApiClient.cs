using System.Net.Http.Json;
using Autos.Web.Models;

namespace Autos.Web.Services;

public class AutosApiClient
{
    private readonly HttpClient _httpClient;

    public AutosApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<AutoViewModel>> GetAutosAsync(CancellationToken cancellationToken = default)
    {
        var result = await _httpClient.GetFromJsonAsync<List<AutoViewModel>>("api/autos", cancellationToken);
        return result ?? new List<AutoViewModel>();
    }

    public async Task<AutoViewModel?> GetAutoAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<AutoViewModel>($"api/autos/{id}", cancellationToken);
    }

    public async Task<(bool success, string? errorMessage, AutoViewModel? result)> CreateAutoAsync(AutoViewModel model, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync("api/autos", model, cancellationToken);
        return await HandleResponse(response, cancellationToken);
    }

    public async Task<(bool success, string? errorMessage, AutoViewModel? result)> UpdateAutoAsync(int id, AutoViewModel model, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/autos/{id}", model, cancellationToken);
        return await HandleResponse(response, cancellationToken);
    }

    public async Task<(bool success, string? errorMessage)> DeleteAutoAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.DeleteAsync($"api/autos/{id}", cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            return (true, null);
        }

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return (false, string.IsNullOrWhiteSpace(content) ? "No se pudo eliminar el auto." : content);
    }

    private static async Task<(bool success, string? errorMessage, AutoViewModel? result)> HandleResponse(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadFromJsonAsync<AutoViewModel>(cancellationToken: cancellationToken);
            return (true, null, body);
        }

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return (false, string.IsNullOrWhiteSpace(content) ? "Ocurrió un error al procesar la solicitud." : content, null);
    }
}
