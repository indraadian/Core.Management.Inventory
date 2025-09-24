using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructures.Persistence.Configurations;
public class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.HasKey(x => x.Id);
        builder.OwnsOne(x => x.Price, price =>
        {
            price.Property(p => p.Amount).IsRequired().HasPrecision(18, 2);
            price.Property(p => p.Currency).IsRequired().HasMaxLength(3);
        });

        builder.HasMany(x => x.Inventories)
               .WithOne(i => i.Item)
               .HasForeignKey(i => i.ItemId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
