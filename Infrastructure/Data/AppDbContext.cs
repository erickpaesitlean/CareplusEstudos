using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Convenio> Convenios { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Convenio>(entity =>
            {
                entity.ToTable("TB_CONVENIO", "ERICK");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                      .HasColumnName("ID");

                entity.Property(e => e.Nome)
                      .HasColumnName("NOME")
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(e => e.Descricao)
                      .HasColumnName("DESCRICAO")
                      .HasMaxLength(300);

                entity.Property(e => e.Ativo)
                      .HasColumnName("ATIVO")
                      .HasMaxLength(1)
                      .IsRequired();
            });
        }
    }
}
