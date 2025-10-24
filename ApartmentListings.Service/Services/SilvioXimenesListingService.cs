using ApartmentListings.Service.Contexts;
using ApartmentListings.Service.Interfaces;
using ApartmentListings.Service.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ApartmentListings.Service.Services
{
  public class SilvioXimenesListingService : ISilvioXimenesListingService
  {
    private readonly ApplicationDbContext _context;
    private readonly ILogger<SilvioXimenesListingService> _logger;

    public SilvioXimenesListingService(ApplicationDbContext context, ILogger<SilvioXimenesListingService> logger)
    {
      _context = context;
      _logger = logger;
    }

    public async Task<RawListingSilvioXimenes> AddListingAsync(RawListingSilvioXimenes listing)
    {
      try
      {
        _context.RawListingsSilvioXimenes.Add(listing);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Added Silvio Ximenes listing with ID {Id}", listing.Id);
        return listing;
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error adding Silvio Ximenes listing");
        throw;
      }
    }

    public async Task<RawListingSilvioXimenes?> GetListingByIdAsync(int id)
    {
      return await _context.RawListingsSilvioXimenes.FindAsync(id);
    }

    public async Task<RawListingSilvioXimenes?> GetByListingIdAsync(long listingId)
    {
      return await _context.RawListingsSilvioXimenes
          .FirstOrDefaultAsync(l => l.ListingId == listingId);
    }

    public async Task<List<RawListingSilvioXimenes>> SearchListingsAsync(
        string? purpose = null,
        string? category = null,
        string? districtName = null,
        string? cityName = null,
        decimal? minAmount = null,
        decimal? maxAmount = null,
        int? minBedrooms = null,
        int? minGarage = null,
        string? status = null)
    {
      var query = _context.RawListingsSilvioXimenes.AsQueryable();

      if (!string.IsNullOrEmpty(purpose))
        query = query.Where(l => l.Purpose == purpose);

      if (!string.IsNullOrEmpty(category))
        query = query.Where(l => l.Category == category);

      if (!string.IsNullOrEmpty(districtName))
        query = query.Where(l => l.DistrictName == districtName);

      if (!string.IsNullOrEmpty(cityName))
        query = query.Where(l => l.CityName == cityName);

      if (minAmount.HasValue)
        query = query.Where(l => l.Amount >= minAmount.Value);

      if (maxAmount.HasValue)
        query = query.Where(l => l.Amount <= maxAmount.Value);

      if (minBedrooms.HasValue)
        query = query.Where(l => l.Bedrooms >= minBedrooms.Value);

      if (minGarage.HasValue)
        query = query.Where(l => l.Garage >= minGarage.Value);

      if (!string.IsNullOrEmpty(status))
        query = query.Where(l => l.Status == status);

      return await query.OrderBy(l => l.Amount).ToListAsync();
    }

    public async Task<List<RawListingSilvioXimenes>> GetRecentlyImportedAsync(int hours)
    {
      var cutoffTime = DateTime.UtcNow.AddHours(-hours);
      return await _context.RawListingsSilvioXimenes
          .Where(l => l.ImportedAt >= cutoffTime)
          .OrderByDescending(l => l.ImportedAt)
          .ToListAsync();
    }

    public async Task<List<RawListingSilvioXimenes>> GetByBuiltYearAsync(int minYear, int? maxYear = null)
    {
      var query = _context.RawListingsSilvioXimenes
          .Where(l => l.BuiltYear >= minYear);

      if (maxYear.HasValue)
        query = query.Where(l => l.BuiltYear <= maxYear.Value);

      return await query
          .OrderByDescending(l => l.BuiltYear)
          .ToListAsync();
    }

    public async Task<List<RawListingSilvioXimenes>> GetByCompanyAsync(long companyId)
    {
      return await _context.RawListingsSilvioXimenes
          .Where(l => l.CompanyId == companyId)
          .OrderByDescending(l => l.ImportedAt)
          .ToListAsync();
    }

    public async Task<RawListingSilvioXimenes> UpdateListingAsync(RawListingSilvioXimenes listing)
    {
      try
      {
        _context.RawListingsSilvioXimenes.Update(listing);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Updated Silvio Ximenes listing with ID {Id}", listing.Id);
        return listing;
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error updating Silvio Ximenes listing with ID {Id}", listing.Id);
        throw;
      }
    }

    public async Task DeleteListingAsync(int id)
    {
      var listing = await _context.RawListingsSilvioXimenes.FindAsync(id);
      if (listing != null)
      {
        _context.RawListingsSilvioXimenes.Remove(listing);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Deleted Silvio Ximenes listing with ID {Id}", id);
      }
    }

    public async Task<bool> ListingExistsAsync(long listingId)
    {
      return await _context.RawListingsSilvioXimenes
          .AnyAsync(l => l.ListingId == listingId);
    }
  }

}
