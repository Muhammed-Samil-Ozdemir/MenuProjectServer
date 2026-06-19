using MenuProject.WebAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MenuProject.WebAPI.Configurations;

public sealed class FoodConfiguration : IEntityTypeConfiguration<Food>
{
    public void Configure(EntityTypeBuilder<Food> builder)
    {
        builder.ToTable("Foods");
        
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Price)
            .HasColumnType("decimal(18,2)")
            .IsRequired();
        
        builder.HasOne(x => x.Category)
            .WithMany(x => x.Foods)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}