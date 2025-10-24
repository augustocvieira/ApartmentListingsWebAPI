using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApartmentListings.Service.Models
{
  [Table("raw_listings_larimv", Schema = "public")]
  public class RawListingLarimv
  {
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [Column("codigo")]
    public int Codigo { get; set; }

    [Column("finalidade")]
    [MaxLength(50)]
    public string? Finalidade { get; set; }

    [Column("titulo")]
    public string? Titulo { get; set; }

    [Column("endereco")]
    public string? Endereco { get; set; }

    [Column("bairro")]
    [MaxLength(100)]
    public string? Bairro { get; set; }

    [Column("slug")]
    public string? Slug { get; set; }

    [Column("destaque")]
    [MaxLength(50)]
    public string? Destaque { get; set; }

    [Column("valor")]
    [Precision(12, 2)]
    public decimal? Valor { get; set; }

    [Column("condominio")]
    [Precision(12, 2)]
    public decimal? Condominio { get; set; }

    [Column("iptu")]
    [Precision(12, 2)]
    public decimal? Iptu { get; set; }

    [Column("valor_total")]
    [Precision(12, 2)]
    public decimal? ValorTotal { get; set; }

    [Column("tipo_medida")]
    [MaxLength(10)]
    public string? TipoMedida { get; set; }

    [Column("area_interna")]
    [Precision(8, 2)]
    public decimal? AreaInterna { get; set; }

    [Column("area_externa")]
    [Precision(8, 2)]
    public decimal? AreaExterna { get; set; }

    [Column("area_lote")]
    [Precision(8, 2)]
    public decimal? AreaLote { get; set; }

    [Column("quartos")]
    public int? Quartos { get; set; }

    [Column("suite")]
    public int? Suite { get; set; }

    [Column("vaga")]
    public int? Vaga { get; set; }

    [Column("banheiro")]
    public int? Banheiro { get; set; }

    [Column("sala")]
    public int? Sala { get; set; }

    [Column("elevador")]
    public int? Elevador { get; set; }

    [Column("andar")]
    public int? Andar { get; set; }

    [Column("andares")]
    public int? Andares { get; set; }

    [Column("unidades_por_andar")]
    public int? UnidadesPorAndar { get; set; }

    [Column("total_unidades")]
    public int? TotalUnidades { get; set; }

    [Column("permite_animais")]
    public bool? PermiteAnimais { get; set; }

    [Column("desconto")]
    public bool? Desconto { get; set; }

    [Column("lancamento")]
    public bool? Lancamento { get; set; }

    [Column("empreendimento")]
    public bool? Empreendimento { get; set; }

    [Column("sob_consulta")]
    public bool? SobConsulta { get; set; }

    [Column("latitude")]
    public double? Latitude { get; set; }

    [Column("longitude")]
    public double? Longitude { get; set; }

    [Column("foto_webp")]
    public string? FotoWebp { get; set; }

    [Column("foto_jpg")]
    public string? FotoJpg { get; set; }

    [Column("created_at")]
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at")]
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime? UpdatedAt { get; set; }
  }
}
