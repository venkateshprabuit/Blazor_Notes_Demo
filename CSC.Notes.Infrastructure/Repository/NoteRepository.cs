using CSC.Notes.Application.Interfaces;
using CSC.Notes.Domain.Dtos;
using CSC.Notes.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Entity = CSC.Notes.Domain.Entities;

namespace CSC.Notes.Infrastructure.Repository
{
    internal class NoteRepository(NoteContext context) : INoteRepository
    {
        public async Task AddOrUpdateNoteAsync(Entity.Note note)
        {
            if (note.Id > 0)
                context.Update(note);
            else
                await context.AddAsync(note);

            await context.SaveChangesAsync();
        }

        public async Task DeleteNoteByIdAsync(int id)
        {
            var existing_note = await this.GetNoteByIdAsync(id);
            if (existing_note != null)
            {
                context.Remove(existing_note);
                await context.SaveChangesAsync();
            }
        }

        public async Task<Entity.Note?> GetNoteByIdAsync(int id)
        {
            return await context.Notes.SingleOrDefaultAsync(x => x.Id == id);
        }

        public async Task<PaginatedResultDto<Entity.Note>> GetNotesAsync(int skip = 0, int take = 10)
        {
            var filteredResult = await context.Notes
                .OrderByDescending(desc => desc.NotesText)
                .Skip(skip).Take(take)
                .ToListAsync();

            return new PaginatedResultDto<Entity.Note>
            {
                Data = filteredResult,
                TotalRecords = await context.Notes.CountAsync(),
            };
        }
    }
}
