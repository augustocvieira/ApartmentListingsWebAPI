using ApartmentListings.Service.Contexts;
using ApartmentListings.Service.Interfaces;
using ApartmentListings.Service.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ApartmentListings.Service.Services
{
  public class LarimvListingService : ILarimvListingService
  {
    private readonly ApplicationDbContext _context;
    private readonly ILogger<LarimvListingService> _logger;

    public LarimvListingService(ApplicationDbContext context, ILogger<LarimvListingService> logger)
    {
      _context = context;
      _logger = logger;
    }

    public async Task<RawListingLarimv> AddListingAsync(RawListingLarimv listing)
    {
      try
      {
        _context.RawListingsLarimv.Add(listing);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Added Larimv listing with ID {Id}", listing.Id);
        return listing;
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error adding Larimv listing");
        throw;
      }
    }

    public async Task<RawListingLarimv?> GetListingByIdAsync(int id)
    {
      return await _context.RawListingsLarimv.FindAsync(id);
    }

    public async Task<RawListingLarimv?> GetListingByCodigoAsync(int codigo)
    {
      return await _context.RawListingsLarimv
          .FirstOrDefaultAsync(l => l.Codigo == codigo);
    }

    public async Task<List<RawListingLarimv>> SearchListingsAsync(
        string? finalidade = null,
        string? bairro = null,
        decimal? minValor = null,
        decimal? maxValor = null,
        int? minQuartos = null,
        bool? lancamento = null)
    {
      var query = _context.RawListingsLarimv.AsQueryable();

      if (!string.IsNullOrEmpty(finalidade))
        query = query.Where(l => l.Finalidade == finalidade);

      if (!string.IsNullOrEmpty(bairro))
        query = query.Where(l => l.Bairro == bairro);

      if (minValor.HasValue)
        query = query.Where(l => l.Valor >= minValor.Value);

      if (maxValor.HasValue)
        query = query.Where(l => l.Valor <= maxValor.Value);

      if (minQuartos.HasValue)
        query = query.Where(l => l.Quartos >= minQuartos.Value);

      if (lancamento.HasValue)
        query = query.Where(l => l.Lancamento == lancamento.Value);

      return await query.OrderBy(l => l.Valor).ToListAsync();
    }

    public async Task<List<RawListingLarimv>> GetListingsWithParkingAsync(int minVagas)
    {
      return await _context.RawListingsLarimv
          .Where(l => l.Vaga >= minVagas)
          .OrderByDescending(l => l.Vaga)
          .ToListAsync();
    }

    public async Task<List<RawListingLarimv>> GetPetFriendlyListingsAsync(string? bairro = null)
    {
      var query = _context.RawListingsLarimv
          .Where(l => l.PermiteAnimais == true);

      if (!string.IsNullOrEmpty(bairro))
        query = query.Where(l => l.Bairro == bairro);

      return await query.ToListAsync();
    }

    public async Task<List<RawListingLarimv>> GetNewListingsAsync(int days)
    {
      var cutoffDate = DateTime.UtcNow.AddDays(-days);
      return await _context.RawListingsLarimv
          .Where(l => l.Lancamento == true && l.CreatedAt >= cutoffDate)
          .OrderByDescending(l => l.CreatedAt)
          .ToListAsync();
    }

    public async Task<List<RawListingLarimv>> GetDiscountedListingsAsync()
    {
      return await _context.RawListingsLarimv
          .Where(l => l.Desconto == true)
          .OrderBy(l => l.Valor)
          .ToListAsync();
    }

    public async Task<RawListingLarimv> UpdateListingAsync(RawListingLarimv listing)
    {
      try
      {
        _context.RawListingsLarimv.Update(listing);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Updated Larimv listing with ID {Id}", listing.Id);
        return listing;
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error updating Larimv listing with ID {Id}", listing.Id);
        throw;
      }
    }

    public async Task DeleteListingAsync(int id)
    {
      var listing = await _context.RawListingsLarimv.FindAsync(id);
      if (listing != null)
      {
        _context.RawListingsLarimv.Remove(listing);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Deleted Larimv listing with ID {Id}", id);
      }
    }

    public async Task<bool> ListingExistsAsync(int codigo)
    {
      return await _context.RawListingsLarimv
          .AnyAsync(l => l.Codigo == codigo);
    }
  }

}
