using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class LoafTypeConfiguration : IEntityTypeConfiguration<LoafType>
{
    public void Configure(EntityTypeBuilder<LoafType> builder)
    {
        // Define table name
        builder.ToTable("LoafTypes");

        // Set primary key
        builder.HasKey(m => m.Id);

        // Configure properties
        builder.Property(m => m.Name)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(m => m.Ingredients)               
               .HasMaxLength(2048);

        builder.Property(m => m.PictureUrl)               
               .HasMaxLength(1024);        

        // Configure Created and LastModified properties to be handled as immutable and modifiable timestamps
        builder.Property(m => m.Created)
               .IsRequired()
               .ValueGeneratedOnAdd();

        builder.Property(m => m.LastModified)
               .IsRequired()
               .ValueGeneratedOnUpdate();

        // Optional: Add indexes for better query performance
        builder.HasIndex(m => m.Name)
               .IsUnique();
    }
}