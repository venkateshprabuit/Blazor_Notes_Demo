using CSC.Notes.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CSC.Notes.Infrastructure.Database
{
    internal class NoteContext(DbContextOptions<NoteContext> options) : DbContext(options)
    {
        public DbSet<Note> Notes { get; set; }  

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Note>(entity =>
            {
                entity.ToTable("Note");

                entity.HasKey(e => e.Id)
                .HasName($"pk_{nameof(Note)}_id");

                entity.Property(e => e.Id)
                    .IsRequired()
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.NotesText).IsRequired();

                entity.Property(e => e.Severity).IsRequired();
            });
        }
    }
}