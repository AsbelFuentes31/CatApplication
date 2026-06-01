using System.Net;
using System.Net.Http.Json;
using CatApplication.Models;
using CatApplication.Options;
using Microsoft.Extensions.Options;

namespace CatApplication.Services
{
    public sealed class CatApiService(HttpClient httpClient, IOptions<TheCatApiOptions> options) : ICatApiService
    {
        private readonly TheCatApiOptions _options = options.Value;

        public async Task<List<CatBreedDto>> GetBreedsAsync(CancellationToken cancellationToken = default) 
        {
            EnsureBaseUrlConfigured();

            using var response = await httpClient.GetAsync("breeds", cancellationToken = default);
            await EnsureSuccesStatusCodeAsync(response, cancellationToken);

            return await response.Content.ReadFromJsonAsync<List<CatBreedDto>>(cancellationToken) ?? [];
        }

        public async Task<List<CatImageDto>> GetImagesByBreedAsync(string breedId, int limit, CancellationToken cancellationToken = default) 
        {
            EnsureBaseUrlConfigured();

            if (string.IsNullOrWhiteSpace(breedId))
            {
                throw new ArgumentException("El identificador de razas es requerido", nameof(breedId));
            }

            if (limit < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(limit), "El limite debe ser mayor que 0.");
            }

            var endpoint = $"images/search?breed_ids={Uri.EscapeDataString(breedId)}&limit={limit}";

            using var response = await httpClient.GetAsync(endpoint, cancellationToken);
            await EnsureSuccesStatusCodeAsync(response, cancellationToken);

            return await response.Content.ReadFromJsonAsync<List<CatImageDto>>(cancellationToken) ?? [];
        }

        private void EnsureBaseUrlConfigured() 
        {
            if (string.IsNullOrWhiteSpace(_options.BaseUrl))
            {
                throw new InvalidOperationException("La configuración TheCatApi:BaseUrl es requerida.");
            }
        }

        private static async Task EnsureSuccesStatusCodeAsync(HttpResponseMessage response, CancellationToken cancellationToken) 
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            var detail = await response.Content.ReadAsStringAsync(cancellationToken);
            var message = response.StatusCode switch
            {
                HttpStatusCode.Unauthorized => "TheCatApi rechazo la solicitud. Verifica la API Key.",
                HttpStatusCode.Forbidden => "No tienes permisos para consumir TheCatApi con la API Key configurada",
                HttpStatusCode.TooManyRequests => "TheCatApi alcanzo el limite de solicitudes. Intenta nuevamente más tarde",
                _ => $"TheCatApi respondió con el estado {(int)response.StatusCode}({response.ReasonPhrase})"
            };

            if (!string.IsNullOrWhiteSpace(detail))
            {
                message = $"{message} Detalle: {detail}";
            }

            throw new HttpRequestException(message, null, response.StatusCode);
        }
    }
}
