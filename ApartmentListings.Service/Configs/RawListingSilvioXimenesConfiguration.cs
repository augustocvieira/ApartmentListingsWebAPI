using ApartmentListings.Service.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApartmentListings.Service.Configs
{
  public class RawListingSilvioXimenesConfiguration : IEntityTypeConfiguration<RawListingSilvioXimenes>
  {
    public void Configure(EntityTypeBuilder<RawListingSilvioXimenes> builder)
    {
      // Table mapping
      builder.ToTable("raw_listings_silvioximenes", "public");

      // Primary key
      builder.HasKey(e => e.Id);

      // Unique constraint on listing_id
      builder.HasIndex(e => e.ListingId)
          .IsUnique()
          .HasDatabaseName("raw_listings_silvioximenes_listing_id_key");

      // Property configurations
      builder.Property(e => e.Id)
          .HasColumnName("id")
          .ValueGeneratedOnAdd()
          .UseIdentityColumn();

      builder.Property(e => e.ListingId)
          .HasColumnName("listing_id")
          .HasColumnType("bigint")
          .IsRequired();

      builder.Property(e => e.CompanyId)
          .HasColumnName("company_id")
          .HasColumnType("bigint");

      builder.Property(e => e.Status)
          .HasColumnName("status")
          .HasColumnType("varchar(50)")
          .HasMaxLength(50);

      builder.Property(e => e.Type)
          .HasColumnName("type")
          .HasColumnType("varchar(50)")
          .HasMaxLength(50);

      builder.Property(e => e.Category)
          .HasColumnName("category")
          .HasColumnType("varchar(50)")
          .HasMaxLength(50);

      builder.Property(e => e.Purpose)
          .HasColumnName("purpose")
          .HasColumnType("varchar(50)")
          .HasMaxLength(50);

      builder.Property(e => e.Title)
          .HasColumnName("title")
          .HasColumnType("text");

      builder.Property(e => e.Description)
          .HasColumnName("description")
          .HasColumnType("text");

      builder.Property(e => e.Street)
          .HasColumnName("street")
          .HasColumnType("text");

      builder.Property(e => e.Number)
          .HasColumnName("number")
          .HasColumnType("text");

      builder.Property(e => e.Complement)
          .HasColumnName("complement")
          .HasColumnType("text");

      builder.Property(e => e.DistrictName)
          .HasColumnName("district_name")
          .HasColumnType("varchar(100)")
          .HasMaxLength(100);

      builder.Property(e => e.CityName)
          .HasColumnName("city_name")
          .HasColumnType("varchar(100)")
          .HasMaxLength(100);

      builder.Property(e => e.StateName)
          .HasColumnName("state_name")
          .HasColumnType("varchar(100)")
          .HasMaxLength(100);

      builder.Property(e => e.CountryName)
          .HasColumnName("country_name")
          .HasColumnType("varchar(100)")
          .HasMaxLength(100);

      builder.Property(e => e.ZipCode)
          .HasColumnName("zip_code")
          .HasColumnType("varchar(20)")
          .HasMaxLength(20);

      builder.Property(e => e.Latitude)
          .HasColumnName("latitude")
          .HasColumnType("double precision");

      builder.Property(e => e.Longitude)
          .HasColumnName("longitude")
          .HasColumnType("double precision");

      builder.Property(e => e.AreaTotal)
          .HasColumnName("area_total")
          .HasColumnType("numeric(10,2)")
          .HasPrecision(10, 2);

      builder.Property(e => e.AreaUseful)
          .HasColumnName("area_useful")
          .HasColumnType("numeric(10,2)")
          .HasPrecision(10, 2);

      builder.Property(e => e.BuiltYear)
          .HasColumnName("built_year")
          .HasColumnType("integer");

      builder.Property(e => e.Bedrooms)
          .HasColumnName("bedrooms")
          .HasColumnType("integer");

      builder.Property(e => e.Bathrooms)
          .HasColumnName("bathrooms")
          .HasColumnType("integer");

      builder.Property(e => e.Suites)
          .HasColumnName("suites")
          .HasColumnType("integer");

      builder.Property(e => e.Garage)
          .HasColumnName("garage")
          .HasColumnType("integer");

      builder.Property(e => e.SaleType)
          .HasColumnName("sale_type")
          .HasColumnType("varchar(50)")
          .HasMaxLength(50);

      builder.Property(e => e.Currency)
          .HasColumnName("currency")
          .HasColumnType("varchar(10)")
          .HasMaxLength(10);

      builder.Property(e => e.Amount)
          .HasColumnName("amount")
          .HasColumnType("numeric(14,2)")
          .HasPrecision(14, 2);

      builder.Property(e => e.AmountMax)
          .HasColumnName("amount_max")
          .HasColumnType("numeric(14,2)")
          .HasPrecision(14, 2);

      builder.Property(e => e.Iptu)
          .HasColumnName("iptu")
          .HasColumnType("numeric(14,2)")
          .HasPrecision(14, 2);

      builder.Property(e => e.Condominio)
          .HasColumnName("condominio")
          .HasColumnType("numeric(14,2)")
          .HasPrecision(14, 2);

      builder.Property(e => e.Commission)
          .HasColumnName("commission")
          .HasColumnType("numeric(6,3)")
          .HasPrecision(6, 3);

      builder.Property(e => e.PickupAt)
          .HasColumnName("pickup_at")
          .HasColumnType("date");

      builder.Property(e => e.SaleCreatedAt)
          .HasColumnName("sale_created_at")
          .HasColumnType("timestamp");

      builder.Property(e => e.SaleUpdatedAt)
          .HasColumnName("sale_updated_at")
          .HasColumnType("timestamp");

      builder.Property(e => e.ImovelUrl)
          .HasColumnName("imovel_url")
          .HasColumnType("text");

      builder.Property(e => e.CreatedAt)
          .HasColumnName("created_at")
          .HasColumnType("timestamp");

      builder.Property(e => e.UpdatedAt)
          .HasColumnName("updated_at")
          .HasColumnType("timestamp");

      builder.Property(e => e.ImportedAt)
          .HasColumnName("imported_at")
          .HasColumnType("timestamp")
          .HasDefaultValueSql("now()")
          .ValueGeneratedOnAdd();
    }
  }
}
