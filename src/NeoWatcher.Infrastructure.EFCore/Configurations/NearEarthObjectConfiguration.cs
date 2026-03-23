using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoWatcher.Domain.Entity.NearEarthObject;

public class NearEarthObjectConfiguration : IEntityTypeConfiguration<NearEarthObject>
{
    public void Configure(EntityTypeBuilder<NearEarthObject> builder)
    {
        ConfigureTable(builder);
        ConfigureProperties(builder);
        ConfigureValueObjects(builder);
    }

    private static void ConfigureTable(EntityTypeBuilder<NearEarthObject> builder)
    {
        builder.ToTable("near_earth_objects");
        builder.HasKey(neo => neo.Id);
    }

    private static void ConfigureProperties(EntityTypeBuilder<NearEarthObject> builder)
    {
        builder.Property(neo => neo.CloseApproachDate)
               .HasColumnName("close_approach_date")
               .HasColumnType("date")
               .IsRequired();

        builder.Property(neo => neo.IsPotentiallyHazardous)
               .HasColumnName("is_potentially_hazardous")
               .IsRequired()
               .HasDefaultValue(false);

        builder.Property(neo => neo.MissDistanceKm)
               .HasColumnName("miss_distance_km")
               .HasPrecision(18, 6)
               .IsRequired();

        builder.Property(neo => neo.CreatedAt)
               .HasColumnName("created_at")
               .IsRequired();

        builder.Property(neo => neo.UpdatedAt)
               .HasColumnName("updated_at");
    }

    private static void ConfigureValueObjects(EntityTypeBuilder<NearEarthObject> builder)
    {
        builder.Property(neo => neo.Id)
               .HasColumnName("id")
               .HasMaxLength(50)
               .IsRequired()
               .HasConversion(
                   id => id.Value,
                   value => NearEarthObjectId.Create(value).Value!
               );

        builder.OwnsOne(neo => neo.Name, name =>
        {
            name.Property(n => n.Value)
                .HasColumnName("name")
                .HasMaxLength(255)
                .IsRequired();
        });

        builder.OwnsOne(neo => neo.EstimatedDiameter, dia =>
        {
            dia.Property(d => d.MinMeters)
               .HasColumnName("estimated_diameter_min_m")
               .HasPrecision(18, 6)
               .IsRequired();

            dia.Property(d => d.MaxMeters)
               .HasColumnName("estimated_diameter_max_m")
               .HasPrecision(18, 6)
               .IsRequired();
        });

        builder.OwnsOne(neo => neo.RelativeVelocity, vel =>
        {
            vel.Property(v => v.Value)
               .HasColumnName("relative_velocity_kmh")
               .HasPrecision(18, 2)
               .IsRequired();
        });
    }
}