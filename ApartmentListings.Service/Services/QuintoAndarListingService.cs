using ApartmentListings.Service.Contexts;
using ApartmentListings.Service.Interfaces;
using ApartmentListings.Service.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApartmentListings.Service.Services
{
  public class QuintoAndarListingService : IQuintoAndarListingService
  {
    private readonly ApplicationDbContext _context;
    private readonly ILogger<QuintoAndarListingService> _logger;

    public QuintoAndarListingService(ApplicationDbContext context, ILogger<QuintoAndarListingService> logger)
    {
      _context = context;
      _logger = logger;
    }

    public async Task<QuintoAndarListing> AddListingAsync(QuintoAndarListing listing)
    {
      try
      {
        _context.QuintoAndarListings.Add(listing);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Added QuintoAndar listing with ID {Id}", listing.Id);
        return listing;
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error adding QuintoAndar listing");
        throw;
      }
    }

    public async Task<QuintoAndarListing?> GetListingByIdAsync(int id)
    {
      return await _context.QuintoAndarListings.FindAsync(id);
    }

    public async Task<QuintoAndarListing?> GetListingByUrlAsync(string url)
    {
      return await _context.QuintoAndarListings
          .FirstOrDefaultAsync(l => l.ListingUrl == url);
    }

    public async Task<List<QuintoAndarListing>> GetListingsByBairroAsync(string bairro)
    {
      return await _context.QuintoAndarListings
          .Where(l => l.Bairro == bairro)
          .OrderByDescending(l => l.DateScraped)
          .ToListAsync();
    }

    public async Task<List<QuintoAndarListing>> GetListingsByCityAsync(string city)
    {
      return await _context.QuintoAndarListings
          .Where(l => l.City == city)
          .OrderByDescending(l => l.DateScraped)
          .ToListAsync();
    }

    public async Task<List<QuintoAndarListing>> SearchListingsAsync(
        string? bairro = null,
        int? minQuartos = null,
        int? minVagas = null,
        float? minArea = null)
    {
      var query = _context.QuintoAndarListings.AsQueryable();

      if (!string.IsNullOrEmpty(bairro))
        query = query.Where(l => l.Bairro == bairro);

      if (minQuartos.HasValue)
        query = query.Where(l => l.Quartos >= minQuartos.Value);

      if (minVagas.HasValue)
        query = query.Where(l => l.Vagas >= minVagas.Value);

      if (minArea.HasValue)
        query = query.Where(l => l.AreaM2 >= minArea.Value);

      return await query.ToListAsync();
    }

    public async Task<QuintoAndarListing> UpdateListingAsync(QuintoAndarListing listing)
    {
      try
      {
        _context.QuintoAndarListings.Update(listing);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Updated QuintoAndar listing with ID {Id}", listing.Id);
        return listing;
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error updating QuintoAndar listing with ID {Id}", listing.Id);
        throw;
      }
    }

    public async Task DeleteListingAsync(int id)
    {
      var listing = await _context.QuintoAndarListings.FindAsync(id);
      if (listing != null)
      {
        _context.QuintoAndarListings.Remove(listing);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Deleted QuintoAndar listing with ID {Id}", id);
      }
    }

    public async Task<bool> ListingExistsAsync(string url)
    {
      return await _context.QuintoAndarListings
          .AnyAsync(l => l.ListingUrl == url);
    }
  }

}
