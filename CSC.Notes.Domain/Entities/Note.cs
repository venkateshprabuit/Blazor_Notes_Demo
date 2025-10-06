using CSC.Notes.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace CSC.Notes.Domain.Entities
{
    public class Note
    {
        public int Id { get; set; }

        [Required]
        public string? NotesText { get; set; }

        [Required]
        public Severity? Severity { get; set; }
    }
}