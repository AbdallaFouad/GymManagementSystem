using GymManagementSystem.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "CapacityCheck",
                "[Capacity] BETWEEN 1 AND 25");

            table.HasCheckConstraint(
                "DateCheck",
                "[EndDate] > [StartDate]");
        });
    }
}   