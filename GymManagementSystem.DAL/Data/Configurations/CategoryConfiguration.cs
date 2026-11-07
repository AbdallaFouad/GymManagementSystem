using GymManagementSystem.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Data.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(N => N.CategoryName)
                .HasMaxLength(20)
                .HasColumnType("varchar");

            builder.HasData(
                    new Category { Id = 1, CategoryName = "Cardio" },
                    new Category { Id = 2, CategoryName = "Stregnth" },
                    new Category { Id = 3, CategoryName = "Yoga" },
                    new Category { Id = 4, CategoryName = "Boxing" },
                    new Category { Id = 5, CategoryName = "Crossfit" }


                );
        }
    }
}
