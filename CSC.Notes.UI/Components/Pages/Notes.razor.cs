using CSC.Notes.Application.Interfaces;
using CSC.Notes.Domain.Dtos;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace CSC.Notes.UI.Components.Pages
{
    public partial class Notes
    {
        [Inject] protected INoteServices? NoteServices { get; set; }

        [Inject] protected NavigationManager? Navigation { get; set; }

        [Inject] protected IJSRuntime? JSRuntime { get; set; }

        [Parameter]
        public PaginatedResultDto<Domain.Entities.Note>? PaginatedNotesData { get; set; }

        private readonly int[] PageSizes = [5, 10, 20, 50];

        private int SelectedPageSize { get; set; } = 10;
        private int CurrentPageIndex { get; set; } = 1;

        protected override async Task OnInitializedAsync() => await LoadPaginatedNotesDataAsync();

        private void NavigateToAddNote(int? id) => Navigation?.NavigateTo($"Note{(id.HasValue ? "/" + id : id)}");

        private async Task DeleteConfirmed(int id)
        {
            ArgumentNullException.ThrowIfNull(JSRuntime);

            bool confirmed = await JSRuntime.InvokeAsync<bool>("confirm", "Are you sure you want to delete this item?");

            if (confirmed)
            {
                ArgumentNullException.ThrowIfNull(NoteServices);
                
                await NoteServices.DeleteNoteByIdAsync(id);

                await LoadPaginatedNotesDataAsync();
            }
        }

        private async Task LoadPaginatedNotesDataAsync()
        {
            ArgumentNullException.ThrowIfNull(NoteServices);

            PaginatedNotesData = await NoteServices.GetNotesAsync((CurrentPageIndex - 1) * SelectedPageSize, SelectedPageSize);

            TotalPages = (int)Math.Ceiling(PaginatedNotesData.TotalRecords / (double)SelectedPageSize);
        }

        private async Task NextPageAsync()
        {
            if (CurrentPageIndex < TotalPages)
            {
                CurrentPageIndex++;
            }

            await LoadPaginatedNotesDataAsync();
        }

        private async Task PreviousPageAsync()
        {
            if (CurrentPageIndex > 1)
            {
                CurrentPageIndex--;
            }

            await LoadPaginatedNotesDataAsync();
        }

        private async Task GoToPageAsync(int pageNumber)
        {
            CurrentPageIndex = pageNumber;

            await LoadPaginatedNotesDataAsync();
        }

        private async Task HandleSelectionChangeAsync(ChangeEventArgs e)
        {
            SelectedPageSize = Convert.ToInt32(e.Value);

            await LoadPaginatedNotesDataAsync();
        }

        private int TotalPages { get; set; }
        private bool IsPreviousDisabled => CurrentPageIndex == 1;
        private bool IsNextDisabled => CurrentPageIndex == TotalPages;

    }
}