using CSC.Notes.Domain.Dtos;
using Entity = CSC.Notes.Domain.Entities;

namespace CSC.Notes.Application.Interfaces
{
    public interface INoteRepository
    {
        Task AddOrUpdateNoteAsync(Entity.Note note);
        Task<PaginatedResultDto<Entity.Note>> GetNotesAsync(int skip = 0, int take = 10);
        Task<Entity.Note?> GetNoteByIdAsync(int id);
        Task DeleteNoteByIdAsync(int id);
    }
}
