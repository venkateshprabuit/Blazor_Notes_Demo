namespace CSC.Notes.Domain.Dtos
{
    public class PaginatedResultDto<TEntity> where TEntity : class
    {
        public IEnumerable<TEntity>? Data { get; set; }
        public int TotalRecords { get; set; }
    }
}
