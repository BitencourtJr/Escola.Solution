using Escola.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Escola.Infrastructure.Data
{
	public class AppDbContext : DbContext
	{
		public DbSet<Professor> Professores { get; set; } = null!;
		public DbSet<Aluno> Alunos { get; set; } = null!;

		public AppDbContext(DbContextOptions<AppDbContext> options)
			: base(options) { }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Professor>(b =>
			{
				b.ToTable("Professores");
				b.HasKey(p => p.Id);
				b.Property(p => p.Nome).IsRequired().HasMaxLength(200);
				b.Property(p => p.LastImportAt).HasColumnType("datetime2");
			});

			modelBuilder.Entity<Aluno>(b =>
			{
				b.ToTable("Alunos");
				b.HasKey(a => a.Id);
				b.Property(a => a.Nome).IsRequired().HasMaxLength(200);
				b.Property(a => a.Mensalidade).HasColumnType("decimal(18,2)");
				b.Property(a => a.DataVencimento).HasColumnType("date");
				b.HasOne(a => a.Professor).WithMany().HasForeignKey(a => a.ProfessorId).OnDelete(DeleteBehavior.Cascade);
			});

			base.OnModelCreating(modelBuilder);
		}
	}
}