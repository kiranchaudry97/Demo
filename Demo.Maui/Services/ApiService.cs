// Dit bestand bevat de client-side API helper voor de MAUI-app.
// Korte uitleg (NL):
// Deze klasse verzorgt HTTP-aanroepen naar de backend API vanuit de MAUI-app.
// Methoden:
// - StuurOrder / StuurOrderCreate: verzend order(aanvraag) naar backend
// - GetBoeken / GetKlanten: haal lijsten op uit de domain database
// - CreateKlant / CreateBoek: maak nieuwe resources aan (server genereert id)
// Opmerking: X-API-KEY header wordt toegevoegd voor development/demo doeleinden.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Json;
using Demo.Models;

namespace Demo.Maui.Services;

public class ApiService
{
    private readonly HttpClient _client;

    public ApiService()
    {
        _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:5001")
        };
        // Demo API key wordt toegevoegd voor eenvoudige authenticatie in de demo-omgeving.
        // Productie: gebruik een veiligere methode (JWT / OAuth2) en sla keys niet in code op.
        _client.DefaultRequestHeaders.Add("X-API-KEY", "demo-key");
    }

    public async Task<OrderResponse> StuurOrder(Order order)
    {
        // Stuurt een volledige Order-entity naar endpoint /api/orders.
        var response = await _client.PostAsJsonAsync("/api/orders", order);
        return await response.Content.ReadFromJsonAsync<OrderResponse>();
    }

    public async Task<OrderResponse> StuurOrderCreate(object dto)
    {
        // Stuurt een compact DTO (OrderCreateDto) naar /api/orders.
        // Deze wordt gebruikt wanneer client alleen klantId, boekId en aantal doorgeeft.
        var response = await _client.PostAsJsonAsync("/api/orders", dto);
        return await response.Content.ReadFromJsonAsync<OrderResponse>();
    }

    public async Task<List<Demo.Models.Boek>> GetBoeken()
    {
        // Haal lijst van beschikbare boeken (seeded in database).
        return await _client.GetFromJsonAsync<List<Demo.Models.Boek>>("/api/boeken");
    }

    public async Task<List<Demo.Models.Klant>> GetKlanten()
    {
        // Haal lijst van klanten. Handig voor selector in de UI.
        return await _client.GetFromJsonAsync<List<Demo.Models.Klant>>("/api/klanten");
    }

    public async Task<Demo.Models.Klant?> CreateKlant(Demo.Models.Klant klant)
    {
        // remove client-side id if present (server generates id now)
        klant.Id = Guid.Empty;
        // Maak nieuwe klant aan op de server. Server genereert zelf het Id.
        var response = await _client.PostAsJsonAsync("/api/klanten", klant);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<Demo.Models.Klant>();
    }

    public async Task<Demo.Models.Boek?> CreateBoek(Demo.Models.Boek boek)
    {
        // remove client-side id if present (server generates id now)
        boek.Id = Guid.Empty;
        // Maak nieuw boek aan op de server. Server genereert zelf het Id.
        var response = await _client.PostAsJsonAsync("/api/boeken", boek);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<Demo.Models.Boek>();
    }
}
