using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssignmentEFCore04.Models;
namespace AssignmentEFCore04.Configurations
{
    public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            builder.ToTable("Managers");
            builder.HasKey(m => m.Id);

            builder.Property(m => m.FullName).IsRequired().HasMaxLength(150);
            builder.Property(m => m.Email).IsRequired().HasMaxLength(200);
            builder.Property(m => m.PhoneNumber).IsRequired().HasMaxLength(20);
            builder.Property(m => m.HireDate).IsRequired().HasColumnType("date");

            builder.HasData(


           new Manager
              {
               Id = 1,
               FullName = "Hossam Fathy",
               Email = "hossam.fathy@nationalbank.example",
               PhoneNumber = "01001234567",
                 HireDate = new DateTime(2018, 3, 1)
                    },


             new Manager
                {
               Id = 2,
                FullName = "Salma Mansour",
                Email = "salma.mansour@nationalbank.example",
                 PhoneNumber = "01007654321",
                HireDate = new DateTime(2020, 9, 15)
                  },


               new Manager
               {
              Id = 3,
              FullName = "Tarek Ezzat",
             Email = "tarek.ezzat@nationalbank.example",
              PhoneNumber = "01112223344",
             HireDate = new DateTime(2021, 1, 10)
                 });
                 }
    }
}
