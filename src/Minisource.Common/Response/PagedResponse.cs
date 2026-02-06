using System.Text.Json.Serialization;

namespace Minisource.Common.Response;

/// <summary>
/// Pagination metadata for list responses.
/// </summary>
public sealed record PaginationMeta
{
    /// <summary>Current page number (1-based)</summary>
    [JsonPropertyName("page")]
    public int Page { get; init; }

    /// <summary>Number of items per page</summary>
    [JsonPropertyName("pageSize")]
    public int PageSize { get; init; }

    /// <summary>Total number of items across all pages</summary>
    [JsonPropertyName("totalCount")]
    public long TotalCount { get; init; }

    /// <summary>Total number of pages</summary>
    [JsonPropertyName("totalPages")]
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;

    /// <summary>Whether there is a next page</summary>
    [JsonPropertyName("hasNextPage")]
    public bool HasNextPage => Page < TotalPages;

    /// <summary>Whether there is a previous page</summary>
    [JsonPropertyName("hasPreviousPage")]
    public bool HasPreviousPage => Page > 1;

    public static PaginationMeta Create(int page, int pageSize, long totalCount) => new()
    {
        Page = page,
        PageSize = pageSize,
        TotalCount = totalCount
    };
}

/// <summary>
/// Paginated response with items and metadata.
/// </summary>
/// <typeparam name="TItem">Type of items in the list</typeparam>
public class PagedResponse<TItem> : BaseResponse
{
    /// <summary>The list of items for the current page</summary>
    [JsonPropertyName("result")]
    public IReadOnlyList<TItem> Result { get; init; } = [];

    /// <summary>Pagination metadata</summary>
    [JsonPropertyName("pagination")]
    public PaginationMeta? Pagination { get; init; }

    public static PagedResponse<TItem> Ok(
        IReadOnlyList<TItem> items,
        int page,
        int pageSize,
        long totalCount,
        string? message = null) => new()
    {
        Success = true,
        ResultCode = ResultCode.Success,
        Message = message,
        Result = items,
        Pagination = PaginationMeta.Create(page, pageSize, totalCount)
    };

    public static PagedResponse<TItem> Empty(int page = 1, int pageSize = 10) => new()
    {
        Success = true,
        ResultCode = ResultCode.Success,
        Result = [],
        Pagination = PaginationMeta.Create(page, pageSize, 0)
    };
}
