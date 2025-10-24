using ApartmentListings.Service.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApartmentListings.Service.Configs
{
  public class QuintoAndarListingConfiguration : IEntityTypeConfiguration<QuintoAndarListing>
  {
    public void Configure(EntityTypeBuilder<QuintoAndarListing> builder)
    {
      // Table mapping
      builder.ToTable("quintoandar_listings", "public");

      // Primary key
      builder.HasKey(e => e.Id);

      // Property configurations
      builder.Property(e => e.Id)
          .HasColumnName("id")
          .ValueGeneratedOnAdd()
          .UseIdentityColumn();

      builder.Property(e => e.ListingUrl)
          .HasColumnName("listing_url")
          .HasColumnType("text");

      builder.Property(e => e.Title)
          .HasColumnName("title")
          .HasColumnType("text");

      builder.Property(e => e.PriceNumeric)
          .HasColumnName("price_numeric")
          .HasColumnType("bigint");

      builder.Property(e => e.CondoAndIptuText)
          .HasColumnName("condo_and_iptu_text")
          .HasColumnType("text");

      builder.Property(e => e.AreaM2)
          .HasColumnName("area_m2")
          .HasColumnType("real");

      builder.Property(e => e.Quartos)
          .HasColumnName("quartos")
          .HasColumnType("integer");

      builder.Property(e => e.Vagas)
          .HasColumnName("vagas")
          .HasColumnType("integer");

      builder.Property(e => e.Endereco)
          .HasColumnName("endereco")
          .HasColumnType("text");

      builder.Property(e => e.Bairro)
          .HasColumnName("bairro")
          .HasColumnType("text");

      builder.Property(e => e.City)
          .HasColumnName("city")
          .HasColumnType("text");

      builder.Property(e => e.DateScraped)
          .HasColumnName("date_scraped")
          .HasColumnType("timestamp")
          .HasDefaultValueSql("now()")
          .ValueGeneratedOnAdd();

      // Unique index on listing_url
      builder.HasIndex(e => e.ListingUrl)
          .IsUnique()
          .HasDatabaseName("quintoandar_listings_listing_url_idx");
    }
  }
}
