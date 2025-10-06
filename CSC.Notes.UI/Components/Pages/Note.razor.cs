using CSC.Notes.Application.Interfaces;
using CSC.Notes.Domain.Enums;
using Microsoft.AspNetCore.Components;

namespace CSC.Notes.UI.Components.Pages
{
    public partial class Note
    {
        [Parameter]
        public int? Id { get; set; }

        [Inject] protected NavigationManager? Navigation { get; set; }

        [Inject] protected INoteServices? NoteServices { get; set; }

        protected Domain.Entities.Note NoteDto { get; set; } = new();

        protected override async Task OnParametersSetAsync()
        {
            if (Id.HasValue)
            {
                ArgumentNullException.ThrowIfNull(NoteServices);

                var existing_note = await NoteServices.GetNoteByIdAsync(Id.GetValueOrDefault());
                if (existing_note != null)
                {
                    NoteDto = existing_note;
                }
            }
        }

        private void HandleSelectionChange(ChangeEventArgs e)
        {
            var severity = (Severity)Enum.Parse(typeof(Severity), $"{e.Value}");
            NoteDto.Severity = severity;
        }


        protected async Task SaveUser()
        {
            ArgumentNullException.ThrowIfNull(NoteServices);

            await NoteServices.AddOrUpdateNoteAsync(NoteDto);

            Cancel();
        }

        private void Cancel()
        {
            ArgumentNullException.ThrowIfNull(Navigation);
            Navigation.NavigateTo("/notes");
        }
    }
}