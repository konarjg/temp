using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pgvector;

namespace SkinCareAgent.Entities;

public class Product
{
    public required long Id { get; set; }
    public required long UserId { get; set; }
    public required string Name { get; set; }   
    public required string Category { get; set; }  
    public required string Ingredients { get; set; } 
    public Vector? Embedding { get; set; }
    
    public virtual User User { get; set; }
}

public class ProductConfig : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable($"{nameof(Product)}s");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Embedding).HasColumnType("vector(1024)");
        
        builder.HasIndex(p => p.Embedding)
            .HasMethod("hnsw") 
            .HasOperators("vector_cosine_ops");
    }
}