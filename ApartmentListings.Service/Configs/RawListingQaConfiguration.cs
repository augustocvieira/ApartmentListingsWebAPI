using ApartmentListings.Service.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApartmentListings.Service.Configs
{
  public class RawListingQaConfiguration : IEntityTypeConfiguration<RawListingQa>
  {
    public void Configure(EntityTypeBuilder<RawListingQa> builder)
    {
      // Table mapping
      builder.ToTable("raw_listings_qa", "public");

      // Primary key
      builder.HasKey(e => e.Id);

      // Unique constraint on title and address combination
      builder.HasIndex(e => new { e.Title, e.Address })
          .IsUnique()
          .HasDatabaseName("unique_title_address");

      // Property configurations
      builder.Property(e => e.Id)
          .HasColumnName("id")
          .ValueGeneratedOnAdd()
          .UseIdentityColumn();

      builder.Property(e => e.Title)
          .HasColumnName("title")
          .HasColumnType("text")
          .IsRequired();

      builder.Property(e => e.Price)
          .HasColumnName("price")
          .HasColumnType("text");

      builder.Property(e => e.CondoFee)
          .HasColumnName("condo_fee")
          .HasColumnType("text");

      builder.Property(e => e.Details)
          .HasColumnName("details")
          .HasColumnType("text");

      builder.Property(e => e.Address)
          .HasColumnName("address")
          .HasColumnType("text");

      builder.Property(e => e.CreatedAt)
          .HasColumnName("created_at")
          .HasColumnType("timestamp")
          .HasDefaultValueSql("CURRENT_TIMESTAMP")
          .ValueGeneratedOnAdd();

      builder.Property(e => e.UpdatedAt)
          .HasColumnName("updated_at")
          .HasColumnType("timestamp")
          .HasDefaultValueSql("CURRENT_TIMESTAMP")
          .ValueGeneratedOnAddOrUpdate();

      builder.Property(e => e.Bairro)
          .HasColumnName("bairro")
          .HasColumnType("text");
    }
  }
}
