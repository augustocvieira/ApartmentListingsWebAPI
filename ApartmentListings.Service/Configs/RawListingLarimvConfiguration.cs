using ApartmentListings.Service.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApartmentListings.Service.Configs
{
  public class RawListingLarimvConfiguration : IEntityTypeConfiguration<RawListingLarimv>
  {
    public void Configure(EntityTypeBuilder<RawListingLarimv> builder)
    {
      // Table mapping
      builder.ToTable("raw_listings_larimv", "public");

      // Primary key
      builder.HasKey(e => e.Id);

      // Unique constraint on codigo
      builder.HasIndex(e => e.Codigo)
          .IsUnique()
          .HasDatabaseName("raw_listings_larimv_codigo_key");

      // Property configurations
      builder.Property(e => e.Id)
          .HasColumnName("id")
          .ValueGeneratedOnAdd()
          .UseIdentityColumn();

      builder.Property(e => e.Codigo)
          .HasColumnName("codigo")
          .HasColumnType("integer")
          .IsRequired();

      builder.Property(e => e.Finalidade)
          .HasColumnName("finalidade")
          .HasColumnType("varchar(50)")
          .HasMaxLength(50);

      builder.Property(e => e.Titulo)
          .HasColumnName("titulo")
          .HasColumnType("text");

      builder.Property(e => e.Endereco)
          .HasColumnName("endereco")
          .HasColumnType("text");

      builder.Property(e => e.Bairro)
          .HasColumnName("bairro")
          .HasColumnType("varchar(100)")
          .HasMaxLength(100);

      builder.Property(e => e.Slug)
          .HasColumnName("slug")
          .HasColumnType("text");

      builder.Property(e => e.Destaque)
          .HasColumnName("destaque")
          .HasColumnType("varchar(50)")
          .HasMaxLength(50);

      builder.Property(e => e.Valor)
          .HasColumnName("valor")
          .HasColumnType("numeric(12,2)")
          .HasPrecision(12, 2);

      builder.Property(e => e.Condominio)
          .HasColumnName("condominio")
          .HasColumnType("numeric(12,2)")
          .HasPrecision(12, 2);

      builder.Property(e => e.Iptu)
          .HasColumnName("iptu")
          .HasColumnType("numeric(12,2)")
          .HasPrecision(12, 2);

      builder.Property(e => e.ValorTotal)
          .HasColumnName("valor_total")
          .HasColumnType("numeric(12,2)")
          .HasPrecision(12, 2);

      builder.Property(e => e.TipoMedida)
          .HasColumnName("tipo_medida")
          .HasColumnType("varchar(10)")
          .HasMaxLength(10);

      builder.Property(e => e.AreaInterna)
          .HasColumnName("area_interna")
          .HasColumnType("numeric(8,2)")
          .HasPrecision(8, 2);

      builder.Property(e => e.AreaExterna)
          .HasColumnName("area_externa")
          .HasColumnType("numeric(8,2)")
          .HasPrecision(8, 2);

      builder.Property(e => e.AreaLote)
          .HasColumnName("area_lote")
          .HasColumnType("numeric(8,2)")
          .HasPrecision(8, 2);

      builder.Property(e => e.Quartos)
          .HasColumnName("quartos")
          .HasColumnType("integer");

      builder.Property(e => e.Suite)
          .HasColumnName("suite")
          .HasColumnType("integer");

      builder.Property(e => e.Vaga)
          .HasColumnName("vaga")
          .HasColumnType("integer");

      builder.Property(e => e.Banheiro)
          .HasColumnName("banheiro")
          .HasColumnType("integer");

      builder.Property(e => e.Sala)
          .HasColumnName("sala")
          .HasColumnType("integer");

      builder.Property(e => e.Elevador)
          .HasColumnName("elevador")
          .HasColumnType("integer");

      builder.Property(e => e.Andar)
          .HasColumnName("andar")
          .HasColumnType("integer");

      builder.Property(e => e.Andares)
          .HasColumnName("andares")
          .HasColumnType("integer");

      builder.Property(e => e.UnidadesPorAndar)
          .HasColumnName("unidades_por_andar")
          .HasColumnType("integer");

      builder.Property(e => e.TotalUnidades)
          .HasColumnName("total_unidades")
          .HasColumnType("integer");

      builder.Property(e => e.PermiteAnimais)
          .HasColumnName("permite_animais")
          .HasColumnType("boolean");

      builder.Property(e => e.Desconto)
          .HasColumnName("desconto")
          .HasColumnType("boolean");

      builder.Property(e => e.Lancamento)
          .HasColumnName("lancamento")
          .HasColumnType("boolean");

      builder.Property(e => e.Empreendimento)
          .HasColumnName("empreendimento")
          .HasColumnType("boolean");

      builder.Property(e => e.SobConsulta)
          .HasColumnName("sob_consulta")
          .HasColumnType("boolean");

      builder.Property(e => e.Latitude)
          .HasColumnName("latitude")
          .HasColumnType("double precision");

      builder.Property(e => e.Longitude)
          .HasColumnName("longitude")
          .HasColumnType("double precision");

      builder.Property(e => e.FotoWebp)
          .HasColumnName("foto_webp")
          .HasColumnType("text");

      builder.Property(e => e.FotoJpg)
          .HasColumnName("foto_jpg")
          .HasColumnType("text");

      builder.Property(e => e.CreatedAt)
          .HasColumnName("created_at")
          .HasColumnType("timestamp")
          .HasDefaultValueSql("now()")
          .ValueGeneratedOnAdd();

      builder.Property(e => e.UpdatedAt)
          .HasColumnName("updated_at")
          .HasColumnType("timestamp")
          .HasDefaultValueSql("now()")
          .ValueGeneratedOnAddOrUpdate();
    }
  }
}
