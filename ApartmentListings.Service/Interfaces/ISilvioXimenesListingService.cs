using ApartmentListings.Service.Models;

namespace ApartmentListings.Service.Interfaces
{
  public interface ISilvioXimenesListingService
  {
    Task<RawListingSilvioXimenes> AddListingAsync(RawListingSilvioXimenes listing);
    Task<RawListingSilvioXimenes?> GetListingByIdAsync(int id);
    Task<RawListingSilvioXimenes?> GetByListingIdAsync(long listingId);
    Task<List<RawListingSilvioXimenes>> SearchListingsAsync(string? purpose = null, string? category = null, string? districtName = null, string? cityName = null, decimal? minAmount = null, decimal? maxAmount = null, int? minBedrooms = null, int? minGarage = null, string? status = null);
    Task<List<RawListingSilvioXimenes>> GetRecentlyImportedAsync(int hours);
    Task<List<RawListingSilvioXimenes>> GetByBuiltYearAsync(int minYear, int? maxYear = null);
    Task<List<RawListingSilvioXimenes>> GetByCompanyAsync(long companyId);
    Task<RawListingSilvioXimenes> UpdateListingAsync(RawListingSilvioXimenes listing);
    Task DeleteListingAsync(int id);
    Task<bool> ListingExistsAsync(long listingId);
  }
}
