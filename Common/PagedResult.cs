namespace ASP.NET_imtahan_Project.Common;

public class PagedResult<T>
{
    public IReadOnlyList<T> Rows { get; init; } = new List<T>();

    public int Page { get; init; }

    public int PageSize { get; init; }

    public int TotalCount { get; init; }

    public int TotalPages =>
        PageSize == 0
            ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);

    public bool HasPrevious => Page > 1;

    public bool HasNext => Page < TotalPages;

    public static PagedResult<T> Create(
        IEnumerable<T> rows,
        int page,
        int pageSize,
        int totalCount)
    {
        return new PagedResult<T>
        {
            Rows = rows.ToList(),
            Page = page < 1 ? 1 : page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}
