using CatApplication.Models;

namespace CatApplication.Services
{
    public interface ICatApiService
    {
        Task<List<CatBreedDto>> GetBreedsAsync(CancellationToken cancellationToken = default);
        Task<List<CatImageDto>> GetImagesByBreedAsync(
            string breedId,
            int limit,
            CancellationToken cancellationToken = default);
    }
}
