using System.Net.Http.Json;
using CotizadorLaser.Web.Models;

namespace CotizadorLaser.Web.Services;

public sealed class QuoteApiClient(HttpClient httpClient)
{
    public async Task<List<MaterialModel>> GetMaterialsAsync()
    {
        var result = await httpClient.GetFromJsonAsync<List<MaterialModel>>("/api/materials");
        return result ?? [];
    }

    public async Task<OperatingSettingsModel> GetSettingsAsync()
    {
        return await httpClient.GetFromJsonAsync<OperatingSettingsModel>("/api/settings")
               ?? new OperatingSettingsModel();
    }

    public async Task<List<QuoteResponseModel>> GetQuotesAsync()
    {
        var result = await httpClient.GetFromJsonAsync<List<QuoteResponseModel>>("/api/quotes");
        return result ?? [];
    }

    public async Task<QuoteResponseModel> CalculateAsync(QuoteRequestModel request)
    {
        var response = await httpClient.PostAsJsonAsync("/api/quotes/calculate", request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<QuoteResponseModel>()
               ?? throw new InvalidOperationException("La API no devolvio una cotizacion calculada.");
    }

    public async Task<QuoteResponseModel> CreateQuoteAsync(QuoteRequestModel request)
    {
        var response = await httpClient.PostAsJsonAsync("/api/quotes", request);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<QuoteResponseModel>()
               ?? throw new InvalidOperationException("La API no devolvio una cotizacion guardada.");
    }

    public async Task<QuoteResponseModel> UpdateQuoteAsync(int id, QuoteRequestModel request)
    {
        var response = await httpClient.PutAsJsonAsync($"/api/quotes/{id}", request);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<QuoteResponseModel>()
               ?? throw new InvalidOperationException("La API no devolvio la cotizacion actualizada.");
    }

    public async Task DeleteQuoteAsync(int id)
    {
        var response = await httpClient.DeleteAsync($"/api/quotes/{id}");
        await EnsureSuccessAsync(response);
    }

    public async Task<MaterialModel> CreateMaterialAsync(SaveMaterialModel request)
    {
        var response = await httpClient.PostAsJsonAsync("/api/materials", ToApiRequest(request));
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<MaterialModel>()
               ?? throw new InvalidOperationException("La API no devolvio el material creado.");
    }

    public async Task<MaterialModel> UpdateMaterialAsync(SaveMaterialModel request)
    {
        var response = await httpClient.PutAsJsonAsync($"/api/materials/{request.Id}", ToApiRequest(request));
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<MaterialModel>()
               ?? throw new InvalidOperationException("La API no devolvio el material actualizado.");
    }

    public async Task DeleteMaterialAsync(int id)
    {
        var response = await httpClient.DeleteAsync($"/api/materials/{id}");
        await EnsureSuccessAsync(response);
    }

    public async Task<OperatingSettingsModel> UpdateSettingsAsync(OperatingSettingsModel request)
    {
        var response = await httpClient.PutAsJsonAsync("/api/settings", request);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<OperatingSettingsModel>()
               ?? throw new InvalidOperationException("La API no devolvio la configuracion actualizada.");
    }

    private static object ToApiRequest(SaveMaterialModel request) => new
    {
        request.Name,
        request.Kind,
        request.Unit,
        request.UnitCost,
        request.ThicknessMm,
        request.LengthMm,
        request.WidthMm,
        request.WastePercentage,
        request.IsActive
    };

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var details = await response.Content.ReadAsStringAsync();
        throw new InvalidOperationException(string.IsNullOrWhiteSpace(details)
            ? $"La API devolvio el estado {(int)response.StatusCode}."
            : details);
    }
}