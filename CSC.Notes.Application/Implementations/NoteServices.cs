using CSC.Notes.Application.Interfaces;
using CSC.Notes.Domain.Dtos;
using Entity = CSC.Notes.Domain.Entities;

namespace CSC.Notes.Application.Implementations
{
    internal class NoteServices(INoteRepository repository) : INoteServices
    {
        public async Task AddOrUpdateNoteAsync(Entity.Note note)
        {
            await repository.AddOrUpdateNoteAsync(note);
        }

        public async Task DeleteNoteByIdAsync(int id)
        {
            await repository.DeleteNoteByIdAsync(id);
        }

        public async Task<Entity.Note?> GetNoteByIdAsync(int id)
        {
            return await repository.GetNoteByIdAsync(id);
        }

        public async Task<PaginatedResultDto<Entity.Note>?> GetNotesAsync(int skip = 0, int take = 10)
        {
            return await repository.GetNotesAsync(skip, take);
        }
    }
}
