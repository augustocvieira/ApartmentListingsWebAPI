using ApartmentListings.Service.Contexts;
using ApartmentListings.Service.Interfaces;
using ApartmentListings.Service.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ApartmentListings.Service.Services
{
  public class QaListingService : IQaListingService
  {
    private readonly ApplicationDbContext _context;
    private readonly ILogger<QaListingService> _logger;

    public QaListingService(ApplicationDbContext context, ILogger<QaListingService> logger)
    {
      _context = context;
      _logger = logger;
    }

    public async Task<RawListingQa> AddListingAsync(RawListingQa listing)
    {
      try
      {
        _context.RawListingsQa.Add(listing);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Added QA listing with ID {Id}", listing.Id);
        return listing;
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error adding QA listing");
        throw;
      }
    }

    public async Task<RawListingQa?> GetListingByIdAsync(int id)
    {
      return await _context.RawListingsQa.FindAsync(id);
    }

    public async Task<List<RawListingQa>> SearchByTitleAsync(string searchTerm)
    {
      return await _context.RawListingsQa
          .Where(l => l.Title.Contains(searchTerm))
          .OrderByDescending(l => l.CreatedAt)
          .ToListAsync();
    }

    public async Task<List<RawListingQa>> GetByBairroAsync(string bairro)
    {
      return await _context.RawListingsQa
          .Where(l => l.Bairro == bairro)
          .OrderByDescending(l => l.CreatedAt)
          .ToListAsync();
    }

    public async Task<List<RawListingQa>> GetRecentListingsAsync(int days)
    {
      var cutoffDate = DateTime.UtcNow.AddDays(-days);
      return await _context.RawListingsQa
          .Where(l => l.CreatedAt >= cutoffDate)
          .OrderByDescending(l => l.CreatedAt)
          .ToListAsync();
    }

    public async Task<RawListingQa> UpdateListingAsync(RawListingQa listing)
    {
      try
      {
        _context.RawListingsQa.Update(listing);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Updated QA listing with ID {Id}", listing.Id);
        return listing;
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error updating QA listing with ID {Id}", listing.Id);
        throw;
      }
    }

    public async Task DeleteListingAsync(int id)
    {
      var listing = await _context.RawListingsQa.FindAsync(id);
      if (listing != null)
      {
        _context.RawListingsQa.Remove(listing);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Deleted QA listing with ID {Id}", id);
      }
    }

    public async Task<bool> ListingExistsAsync(string title, string address)
    {
      return await _context.RawListingsQa
          .AnyAsync(l => l.Title == title && l.Address == address);
    }
  }

}
