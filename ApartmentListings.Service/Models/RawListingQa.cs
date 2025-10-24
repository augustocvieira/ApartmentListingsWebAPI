using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApartmentListings.Service.Models
{
  [Table("raw_listings_qa", Schema = "public")]
  public class RawListingQa
  {
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [Column("title")]
    public string Title { get; set; } = string.Empty;

    [Column("price")]
    public string? Price { get; set; }

    [Column("condo_fee")]
    public string? CondoFee { get; set; }

    [Column("details")]
    public string? Details { get; set; }

    [Column("address")]
    public string? Address { get; set; }

    [Column("created_at")]
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at")]
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime? UpdatedAt { get; set; }

    [Column("bairro")]
    public string? Bairro { get; set; }
  }
}
