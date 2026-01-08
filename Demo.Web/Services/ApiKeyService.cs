namespace Demo.Web.Services;

// Simpele API-key service voor demo-doeleinden.
// Korte uitleg (NL):
// - Controleert of een aangeleverde X-API-KEY overeenkomt met de verwachte demo-key.
// - Voor productie: vervang deze door een veilige store (Key Vault) en/of JWT.
public class ApiKeyService
{
    public bool IsGeldig(string apiKey)
    {
        return apiKey == "demo-key";
    }
}
