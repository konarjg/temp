using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SkinCareAgent.Entities;

public class User
{
    public required long Id { get; set; } 
    public required string Name { get; set; }
    public required int Age { get; set; }   
    public required string Profile { get; set; }
    
    public virtual List<Product> Products { get; set; }
}

public class UserConfig : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable($"{nameof(User)}s");
        builder.HasKey(u => u.Id);

        builder.HasMany(u => u.Products)
            .WithOne(p => p.User)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired(); 
    }
}