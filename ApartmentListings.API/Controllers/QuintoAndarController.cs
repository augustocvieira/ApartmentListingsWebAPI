using ApartmentListings.Service.Interfaces;
using ApartmentListings.Service.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApartmentListings.API.Controllers
{
  [ApiController]
  [Route("[controller]")]
  public class QuintoAndarController : ControllerBase
  {
    private readonly IQuintoAndarListingService _service;
    private readonly ILogger<QuintoAndarController> _logger;

    public QuintoAndarController(ILogger<QuintoAndarController> logger, IQuintoAndarListingService service)
    {
      _logger = logger;
      _service = service;
    }

    [HttpGet]
    public async Task<IEnumerable<QuintoAndarListing>> GetAsync() 
    {
      return await _service.GetListingsByBairroAsync("Cruzeiro");
    }
  }
}
