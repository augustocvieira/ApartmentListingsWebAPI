using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApartmentListings.Service.Models
{
  [Table("raw_listings_silvioximenes", Schema = "public")]
  public class RawListingSilvioXimenes
  {
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [Column("listing_id")]
    public long ListingId { get; set; }

    [Column("company_id")]
    public long? CompanyId { get; set; }

    [Column("status")]
    [MaxLength(50)]
    public string? Status { get; set; }

    [Column("type")]
    [MaxLength(50)]
    public string? Type { get; set; }

    [Column("category")]
    [MaxLength(50)]
    public string? Category { get; set; }

    [Column("purpose")]
    [MaxLength(50)]
    public string? Purpose { get; set; }

    [Column("title")]
    public string? Title { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("street")]
    public string? Street { get; set; }

    [Column("number")]
    public string? Number { get; set; }

    [Column("complement")]
    public string? Complement { get; set; }

    [Column("district_name")]
    [MaxLength(100)]
    public string? DistrictName { get; set; }

    [Column("city_name")]
    [MaxLength(100)]
    public string? CityName { get; set; }

    [Column("state_name")]
    [MaxLength(100)]
    public string? StateName { get; set; }

    [Column("country_name")]
    [MaxLength(100)]
    public string? CountryName { get; set; }

    [Column("zip_code")]
    [MaxLength(20)]
    public string? ZipCode { get; set; }

    [Column("latitude")]
    public double? Latitude { get; set; }

    [Column("longitude")]
    public double? Longitude { get; set; }

    [Column("area_total")]
    [Precision(10, 2)]
    public decimal? AreaTotal { get; set; }

    [Column("area_useful")]
    [Precision(10, 2)]
    public decimal? AreaUseful { get; set; }

    [Column("built_year")]
    public int? BuiltYear { get; set; }

    [Column("bedrooms")]
    public int? Bedrooms { get; set; }

    [Column("bathrooms")]
    public int? Bathrooms { get; set; }

    [Column("suites")]
    public int? Suites { get; set; }

    [Column("garage")]
    public int? Garage { get; set; }

    [Column("sale_type")]
    [MaxLength(50)]
    public string? SaleType { get; set; }

    [Column("currency")]
    [MaxLength(10)]
    public string? Currency { get; set; }

    [Column("amount")]
    [Precision(14, 2)]
    public decimal? Amount { get; set; }

    [Column("amount_max")]
    [Precision(14, 2)]
    public decimal? AmountMax { get; set; }

    [Column("iptu")]
    [Precision(14, 2)]
    public decimal? Iptu { get; set; }

    [Column("condominio")]
    [Precision(14, 2)]
    public decimal? Condominio { get; set; }

    [Column("commission")]
    [Precision(6, 3)]
    public decimal? Commission { get; set; }

    [Column("pickup_at")]
    public DateOnly? PickupAt { get; set; }

    [Column("sale_created_at")]
    public DateTime? SaleCreatedAt { get; set; }

    [Column("sale_updated_at")]
    public DateTime? SaleUpdatedAt { get; set; }

    [Column("imovel_url")]
    public string? ImovelUrl { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [Column("imported_at")]
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime? ImportedAt { get; set; }
  }
}
