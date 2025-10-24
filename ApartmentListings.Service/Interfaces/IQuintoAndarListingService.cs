using ApartmentListings.Service.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApartmentListings.Service.Interfaces
{
  public interface IQuintoAndarListingService
  {
    Task<QuintoAndarListing> AddListingAsync(QuintoAndarListing listing);
    Task<QuintoAndarListing?> GetListingByIdAsync(int id);
    Task<QuintoAndarListing?> GetListingByUrlAsync(string url);
    Task<List<QuintoAndarListing>> GetListingsByBairroAsync(string bairro);
    Task<List<QuintoAndarListing>> GetListingsByCityAsync(string city);
    Task<List<QuintoAndarListing>> SearchListingsAsync(string? bairro = null, int? minQuartos = null, int? minVagas = null, float? minArea = null);
    Task<QuintoAndarListing> UpdateListingAsync(QuintoAndarListing listing);
    Task DeleteListingAsync(int id);
    Task<bool> ListingExistsAsync(string url);
  }
}
