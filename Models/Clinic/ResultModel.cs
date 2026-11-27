namespace ClinicDirectory_API.Models.Clinic;

public class ResultModel
{
    public int? StatusCode { get; set; } = 200;
    public string? Remark { get; set; } = string.Empty;
    public bool IsSuccess { get; set; } = true;
    public string? TraceId { get; set; } = System.Diagnostics.Activity.Current?.Id;
}

public class ResultModel<T> : ResultModel
{
    public T? Result { get; set; }
}

// For paged list endpoints: Result is a LIST of T, plus a total count.
public class PaginationResultModel<T> : ResultModel<List<T>>
{
    public int ResultCount { get; set; }
}