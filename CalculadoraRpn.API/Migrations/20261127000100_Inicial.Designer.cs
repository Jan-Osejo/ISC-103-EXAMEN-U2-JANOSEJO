using CalculadoraRpn.API.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CalculadoraRpn.API.Migrations
{
    [DbContext(typeof(CalculadoraDbContext))]
    [Migration("20261127000100_Inicial")]
    partial class Inicial
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("ProductVersion", "10.0.14");

            modelBuilder.Entity("CalculadoraRpn.API.Entities.OperacionEntity", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT");
                b.Property<DateTime>("FechaCreacion").HasColumnType("TEXT");
                b.Property<string>("Expresion").IsRequired().HasMaxLength(200).HasColumnType("TEXT");
                b.Property<decimal?>("Resultado").HasColumnType("TEXT");
                b.Property<bool>("EsValida").HasColumnType("INTEGER");
                b.Property<string>("Error").HasColumnType("TEXT");
                b.HasKey("Id");
                b.ToTable("Operaciones");
            });

            modelBuilder.Entity("CalculadoraRpn.API.Entities.PasoEntity", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT");
                b.Property<DateTime>("FechaCreacion").HasColumnType("TEXT");
                b.Property<int>("Orden").HasColumnType("INTEGER");
                b.Property<string>("Token").IsRequired().HasColumnType("TEXT");
                b.Property<string>("Pila").IsRequired().HasColumnType("TEXT");
                b.Property<Guid>("OperacionId").HasColumnType("TEXT");
                b.HasKey("Id");
                b.HasIndex("OperacionId");
                b.ToTable("Pasos");
            });

            modelBuilder.Entity("CalculadoraRpn.API.Entities.PasoEntity", b =>
            {
                b.HasOne("CalculadoraRpn.API.Entities.OperacionEntity", "Operacion")
                    .WithMany("Pasos").HasForeignKey("OperacionId").OnDelete(DeleteBehavior.Cascade).IsRequired();
                b.Navigation("Operacion");
            });

            modelBuilder.Entity("CalculadoraRpn.API.Entities.OperacionEntity", b => b.Navigation("Pasos"));
        }
    }
}
