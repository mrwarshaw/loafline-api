using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class LoafConfiguration : IEntityTypeConfiguration<Loaf>
{
    public void Configure(EntityTypeBuilder<Loaf> builder)
    {
        // Define table name
        builder.ToTable("Loaves");

        // Set primary key
        builder.HasKey(m => m.Id);

        // Configure properties
        builder.Property(m => m.BakedOn);               

        builder.Property(m => m.DeliveredOn);

        builder.HasOne(m => m.Type);

        builder.HasOne(m => m.Recipient);

        // Configure Created and LastModified properties to be handled as immutable and modifiable timestamps
        builder.Property(m => m.Created)
               .IsRequired()
               .ValueGeneratedOnAdd();

        builder.Property(m => m.LastModified)
               .IsRequired()
               .ValueGeneratedOnUpdate();        
    }
}