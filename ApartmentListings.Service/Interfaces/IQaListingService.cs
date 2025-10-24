using ApartmentListings.Service.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApartmentListings.Service.Interfaces
{
  public interface IQaListingService
  {
    Task<RawListingQa> AddListingAsync(RawListingQa listing);
    Task<RawListingQa?> GetListingByIdAsync(int id);
    Task<List<RawListingQa>> SearchByTitleAsync(string searchTerm);
    Task<List<RawListingQa>> GetByBairroAsync(string bairro);
    Task<List<RawListingQa>> GetRecentListingsAsync(int days);
    Task<RawListingQa> UpdateListingAsync(RawListingQa listing);
    Task DeleteListingAsync(int id);
    Task<bool> ListingExistsAsync(string title, string address);
  }
}
