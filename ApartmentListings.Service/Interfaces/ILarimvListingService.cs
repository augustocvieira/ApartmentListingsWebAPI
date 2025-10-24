using ApartmentListings.Service.Models;

namespace ApartmentListings.Service.Interfaces
{
  public interface ILarimvListingService
  {
    Task<RawListingLarimv> AddListingAsync(RawListingLarimv listing);
    Task<RawListingLarimv?> GetListingByIdAsync(int id);
    Task<RawListingLarimv?> GetListingByCodigoAsync(int codigo);
    Task<List<RawListingLarimv>> SearchListingsAsync(string? finalidade = null, string? bairro = null, decimal? minValor = null, decimal? maxValor = null, int? minQuartos = null, bool? lancamento = null);
    Task<List<RawListingLarimv>> GetListingsWithParkingAsync(int minVagas);
    Task<List<RawListingLarimv>> GetPetFriendlyListingsAsync(string? bairro = null);
    Task<List<RawListingLarimv>> GetNewListingsAsync(int days);
    Task<List<RawListingLarimv>> GetDiscountedListingsAsync();
    Task<RawListingLarimv> UpdateListingAsync(RawListingLarimv listing);
    Task DeleteListingAsync(int id);
    Task<bool> ListingExistsAsync(int codigo);
  }
}
