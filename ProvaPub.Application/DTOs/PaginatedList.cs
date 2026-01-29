namespace ProvaPub.Application.DTOs
{
    public class PaginatedList<T>
    {
        public List<T> Items { get; set; }
        public int TotalCount { get; set; }
        public bool HasNext { get { return (Page * PageSize) < TotalCount; } }
        public bool HasPrevios { get { return Page > 1; } }
        public int Page { get; set; }
        public int PageSize { get; set; }

        public PaginatedList<TOut> Map<TOut>(Func<T, TOut> mapper)
        {
            return new PaginatedList<TOut>
            {
                Page = Page,
                PageSize = PageSize,
                TotalCount = TotalCount,
                Items = Items.Select(mapper).ToList()
            };
        }
    }
}
