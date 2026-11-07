using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GymManagementSystem.DAL.Data.Models;
namespace GymManagementSystem.DAL.Data.Configurations
{
    public class MemberConfiguration : GymUserConfiguration<Member>,IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(M => M.CreatedAt).
                HasColumnName("JoinDate")
                .HasDefaultValueSql("GetDate()");
            base.Configure(builder);
        }
    }
}
