using System.Net.Http;
using System.Text;
using System.Text.Json;
using Programări_Salon_Proiect_MAUI.Models;

namespace Programări_Salon_Proiect_MAUI.Services;

public class RestService
{
    private readonly HttpClient _http = new();
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private const string BaseUrl = "http://10.0.2.2:5091";

    private static string ServicesUrl => $"{BaseUrl}/api/Services";
    private static string ProgramariUrl => $"{BaseUrl}/api/Programari";

    public async Task<List<ServiceDto>> GetServiciiAsync()
    {
        var resp = await _http.GetAsync(ServicesUrl);
        resp.EnsureSuccessStatusCode();

        var json = await resp.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<ServiceDto>>(json, _jsonOptions) ?? new();
    }

    public async Task<List<ProgramareDto>> GetProgramariAsync()
    {
        var resp = await _http.GetAsync(ProgramariUrl);
        resp.EnsureSuccessStatusCode();

        var json = await resp.Content.ReadAsStringAsync();
        var raw = JsonSerializer.Deserialize<List<ProgramareRaw>>(json, _jsonOptions) ?? new();
        return raw.Select(p => new ProgramareDto
        {
            Id = p.Id,
            DataOra = p.DataOra,
            ClientEmail = p.Client?.Email,
            ServiceName = p.Service?.Nume
        }).ToList();
    }

    private class ProgramareRaw
    {
        public int Id { get; set; }
        public DateTime DataOra { get; set; }
        public ClientRaw? Client { get; set; }
        public ServiceRaw? Service { get; set; }
    }

    private class ClientRaw
    {
        public string? Email { get; set; }
    }

    private class ServiceRaw
    {
        public string? Nume { get; set; }
    }

    public async Task CreateProgramareAsync(CreateProgramareDto dto)
    {
        var json = JsonSerializer.Serialize(dto, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var resp = await _http.PostAsync(ProgramariUrl, content);
        resp.EnsureSuccessStatusCode();
    }

    public async Task DeleteProgramareAsync(int id)
    {
        var resp = await _http.DeleteAsync($"{ProgramariUrl}/{id}");
        resp.EnsureSuccessStatusCode();
    }
}