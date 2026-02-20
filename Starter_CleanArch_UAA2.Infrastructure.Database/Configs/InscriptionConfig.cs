using Microsoft.EntityFrameworkCore;
using Starter_CleanArch_UAA2.Domain.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Starter_CleanArch_UAA2.Infrastructure.Database.Configs
{
    public class InscriptionConfig : IEntityTypeConfiguration<Inscription>
    {
        public void Configure(EntityTypeBuilder<Inscription> builder)
        {
            builder.ToTable("Inscriptions");

           

            // colonnes

            builder.Property(x => x.Id)
             .ValueGeneratedOnAdd();

            builder.Property(x => x.Mail)
                .HasColumnName("Mail")
                .HasMaxLength(320)
                .IsRequired()
                .IsUnicode();
         

            builder.Property(x => x.NewsAccept)
                .HasColumnName("NewsAccept")
                .IsRequired()
                .HasDefaultValue(false);
            

            builder.Property(x => x.DayNewsAccept)
                .HasColumnName("DayNewsAccept")
            .IsRequired()
            .HasDefaultValue(false);

            builder.Property(x => x.RecapAccept)
                .HasColumnName("RecapAccept")
                .IsRequired()
            .HasDefaultValue(false);






        }





    }
}
