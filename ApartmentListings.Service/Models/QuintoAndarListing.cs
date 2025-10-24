using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApartmentListings.Service.Models
{
  [Table("quintoandar_listings", Schema = "public")]
  public class QuintoAndarListing
  {
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Column("listing_url")]
    public string? ListingUrl { get; set; }

    [Column("title")]
    public string? Title { get; set; }

    [Column("price_numeric")]
    public long? PriceNumeric { get; set; }

    [Column("condo_and_iptu_text")]
    public string? CondoAndIptuText { get; set; }

    [Column("area_m2")]
    public float? AreaM2 { get; set; }

    [Column("quartos")]
    public int? Quartos { get; set; }

    [Column("vagas")]
    public int? Vagas { get; set; }

    [Column("endereco")]
    public string? Endereco { get; set; }

    [Column("bairro")]
    public string? Bairro { get; set; }

    [Column("city")]
    public string? City { get; set; }

    [Column("date_scraped")]
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime? DateScraped { get; set; }
  }
}
