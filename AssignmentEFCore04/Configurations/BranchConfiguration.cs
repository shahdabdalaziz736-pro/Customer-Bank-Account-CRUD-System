using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssignmentEFCore04.Models;
namespace AssignmentEFCore04.Configurations
{
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.ToTable("Branches");
            builder.HasKey(b => b.Code);                                  

            builder.Property(b => b.Code).HasMaxLength(10);
            builder.Property(b => b.Name).IsRequired().HasMaxLength(100);
            builder.Property(b => b.Address).IsRequired().HasMaxLength(250);
            builder.Property(b => b.PhoneNumber).IsRequired().HasMaxLength(20);

            builder.HasOne(b => b.Manager)                                
                   .WithOne(m => m.Branch)                                
                   .HasForeignKey<Branch>(b => b.ManagerId)                
                   .OnDelete(DeleteBehavior.Restrict);


            builder.HasData(

    new Branch
    {
        Code = "CAI-01",
        Name = "Cairo Main Branch",
        Address = "12 Tahrir Square, Cairo",
        PhoneNumber = "0225551234",
        ManagerId = 1
    },


    new Branch
    {
        Code = "ALX-01",
        Name = "Alexandria Branch",
        Address = "45 Corniche Road, Alexandria",
        PhoneNumber = "035551234",
        ManagerId = 2
    },


    new Branch
    {
        Code = "GIZ-01",
        Name = "Giza Branch",
        Address = "7 Pyramids Road, Giza",
        PhoneNumber = "025559876",
        ManagerId = 3
    });


        }
    }
}
